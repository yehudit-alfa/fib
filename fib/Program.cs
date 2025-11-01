using System.CommandLine;
using System.CommandLine.Invocation;

var bundleCommand = new Command("bundle", "Bundle code files to a single file");

var languageOption = new Option<string>(
    aliases: new[] { "--language", "-l" },
    "Choose which programming language files to bundle (e.g., cs, py, all)"
)
{ IsRequired = true };
var outputOption = new Option<FileInfo>(aliases: new[] { "--output", "-o" },  "File path and name");
//outputOption.SetDefaultValue("bundle.txt");


var noteOption = new Option<bool>(aliases: new[] { "--note", "-n" },
 "Include the source code path as a comment in the bundle file");
var sortOption = new Option<string>(aliases: new[] { "--sort", "-s" },
 () => "name", "Sort files by 'name' (default) or 'type'");
sortOption.SetDefaultValue("name");

var removeEmptyLinesOption = new Option<bool>(aliases: new[] { "--remove-empty-lines", "-r" },

    "Remove empty lines from the code before bundling"
);
var authorOption = new Option<string>(
        aliases: new[] { "--author", "-a" },
    "Registering the name of the file creator"
);
var createRspCmd = new Command("create-rsp", "Creates a response file (.rsp) for the bundle command");
bundleCommand.AddOption(languageOption);
bundleCommand.AddOption(outputOption);
bundleCommand.AddOption(noteOption);
bundleCommand.AddOption(sortOption);
bundleCommand.AddOption(removeEmptyLinesOption);
bundleCommand.AddOption(authorOption);

bundleCommand.SetHandler((output, language, note, sort, removeEmptyLines, author) =>
{

    try
    {
        //פתיחת קובץ
        //File.Create(output.FullName);
        //Console.WriteLine("File was created");
        //איזה שפת בחר
        string[] extensions;
        switch (language.ToLower())
        {
            case "java": extensions = new[] { ".java" }; break;
            case "cs": extensions = new[] { ".cs" }; break;
            case "js": extensions = new[] { ".js" }; break;
            case "ts": extensions = new[] { ".ts" }; break;
            case "py": extensions = new[] { ".py" }; break;
            case "all": extensions = new[] { ".java", ".cs", ".js", ".ts", ".py" }; break;
            default:
                Console.WriteLine("Invalid language specified.");
                return;
        }
       
        string folderPath = Directory.GetCurrentDirectory(); // או נתיב אחר
        var files = Directory
            .EnumerateFiles(folderPath, "*.*", SearchOption.AllDirectories)
            .Where(f => extensions.Contains(Path.GetExtension(f)) &&
                        !f.Contains(Path.DirectorySeparatorChar + "bin" + Path.DirectorySeparatorChar) &&
                        !f.Contains(Path.DirectorySeparatorChar + "obj" + Path.DirectorySeparatorChar) &&
                        !f.Contains(Path.DirectorySeparatorChar + "debug" + Path.DirectorySeparatorChar))
            .ToArray();
        //סדר הקבצים בקובץ
        if (sort.ToLower() == "type")
        {
            files = files.OrderBy(f => Path.GetExtension(f)).ThenBy(f => Path.GetFileName(f)).ToArray();
        }
        else if(sort.ToLower() == "name")
        {
            files = files.OrderBy(f => Path.GetFileName(f)).ToArray();
        }
        using (var writer = new StreamWriter(output.FullName, append: true))
        {
           //האם לכתוב את יוצר הקובץ?
            if (!string.IsNullOrWhiteSpace(author))
            {
                
                    writer.WriteLine($"// Author: {author}");
                    writer.WriteLine();
                
            }
            //האם לכתוב את המקור של הקבצים?
            if (note)
            {
               
                    foreach (var file in files)
                    {
                        string relativePath = Path.GetRelativePath(folderPath, file);
                        writer.WriteLine($"// Source file: {relativePath}");
                    }
               
            }
            foreach (var file in files)
            {
                if (removeEmptyLines)
                {
                    var lines = File.ReadAllLines(file)
                        .Where(line => !string.IsNullOrWhiteSpace(line))
                        .ToList();
                    writer.WriteLine(string.Join(Environment.NewLine, lines));
                }
                else
                {
                    writer.WriteLine(File.ReadAllText(file));
                }

                writer.WriteLine(); // שורה ריקה בין קבצים
            }
        }
        
    }

    catch (DirectoryNotFoundException ex)
    {
        Console.WriteLine("Error: File path is invalid");
    }
}, outputOption, languageOption, noteOption, sortOption, removeEmptyLinesOption, authorOption);
createRspCmd.SetHandler(() =>
{
    Console.WriteLine("Let's create your bundle response file (.rsp)!");
    string language;
    while(true)
    {
        Console.Write("Enter programming language (java, cs, py,js,ts, all): ");
        language = Console.ReadLine() ?? "";
        if(language=="java"||language=="cs"||language=="py"||language=="js"||language=="ts"||language=="all")break;
        Console.WriteLine("invalid language, please try again.");
    }


    Console.Write("Enter output file name (e.g., bundle.cs): ");
    string output = Console.ReadLine() ?? "";

    Console.Write("Include source note? (y/n): ");
    string note = Console.ReadLine() ?? "n";

    Console.Write("Sort by (name/type): ");
    string sort = Console.ReadLine() ?? "name";

    Console.Write("Remove empty lines? (y/n): ");
    string removeEmpty = Console.ReadLine() ?? "n";

    Console.Write("Enter author name: ");
    string author = Console.ReadLine() ?? "";

    // בודקים תקינות קלט
    //if (string.IsNullOrWhiteSpace(language) || string.IsNullOrWhiteSpace(output))
    //{
    //    Console.WriteLine("Error: language and output are required.");
    //    return;
    //}
    if (string.IsNullOrWhiteSpace(output))
    {
        output = "bundle.txt";
    }

    string noteFlag = note.ToLower() == "y" ? "--note" : "";
    string removeEmptyFlag = removeEmpty.ToLower() == "y" ? "--remove-empty-lines" : "";

    string commandLine = $"--language {language} --output {output} {noteFlag} --sort {sort} {removeEmptyFlag} --author {author}";

    string rspFileName = "bundleCommand.rsp";
    bundleCommand.InvokeAsync(commandLine.Split(' '));
    Console.WriteLine($"Bundle file '{output}' created successfully!");
    //File.WriteAllText(rspFileName, commandLine);

    //Console.WriteLine($"Response file created successfully: {rspFileName}");
    //Console.WriteLine($"You can now run: dotnet run -- @{rspFileName}");
});


var rootCommand = new RootCommand("Root command for File Bundler CLI");
rootCommand.AddCommand(createRspCmd);

rootCommand.AddCommand(bundleCommand);

await rootCommand.InvokeAsync(args);

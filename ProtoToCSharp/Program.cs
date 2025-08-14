using System.Diagnostics;

//命令式调用protoc.exe
//本项目不需要引用,但需要事先安装Nuget: google.protobuf.tools
const string exePath = @"C:\Users\he\.nuget\packages\google.protobuf.tools\3.27.3\tools\windows_x64\protoc.exe";
const string usingDirectory = @"C:\Users\he\.nuget\packages\google.protobuf.tools\3.27.3\tools";
const string protoDirectory = @"C:\Users\he\Desktop\proto";
const string csDirectory = @"C:\Users\he\Desktop\cs";

var protoFileList = new DirectoryInfo(protoDirectory).GetFiles();
foreach(var item in protoFileList)
{
    var startInfo = new ProcessStartInfo
    {
        FileName = exePath,
        Arguments = $"-I={protoDirectory} --csharp_out={csDirectory} --proto_path={usingDirectory} {item.FullName}",
        UseShellExecute = false,
        RedirectStandardOutput = true,
        CreateNoWindow = false
    };

    using var process = new Process();
    process.StartInfo = startInfo;
    process.Start();

    var output = process.StandardOutput.ReadToEnd();
    Console.WriteLine(output);

    process.WaitForExit();
    Console.WriteLine($"{item.FullName} Completed!");
}

Console.WriteLine("All Done!");
Console.ReadKey();
# How to Edit and Save Excel Files in ASP.NET Core Razor Pages

TXSheetControl.AspNetCore.RazorPages.WorkbookStorage demonstrates this workflow using TX Sheet Control 2.0.0. All business data is synthetic.

[Read the tutorial](https://www.textcontrol.com/blog/2026/12/05/how-to-edit-and-save-excel-files-in-asp-net-core-razor-pages/).

## Run the sample

1. Use Visual Studio 2026 or the .NET 10 SDK. Open `TXSheetControl.AspNetCore.RazorPages.WorkbookStorage.slnx` or use the commands below.
2. Register the `nuget` folder from your licensed TX Sheet Control 2.0.0 download as a NuGet package source, then run `dotnet restore TXSheetControl.AspNetCore.RazorPages.WorkbookStorage.slnx`.
3. Put your signed `tx-sheet-control.license` in `TXSheetControl.Razor.WorkbookStorage/`.
4. Run `dotnet run --project TXSheetControl.Razor.WorkbookStorage/TXSheetControl.Razor.WorkbookStorage.csproj -- --urls http://127.0.0.1:5085 --environment Development`.
5. Open `http://127.0.0.1:5085/api/demo/sign-in` to start the local demonstration.

## Authentication and storage

The fixed demo identity is available only in Development to loopback requests. Connect your existing Identity or OpenID Connect system before deployment. Review the tutorial for authorization, validation, concurrency, and storage boundaries.

## Example files

The `output` folder contains the generated workbook or PDF files for this example.

Product binaries, license files, dependency folders, database files, and build output are excluded. The local host delivers application assets; spreadsheet editing runs in the browser. Server-side parsing or persistence is included only in the examples that demonstrate those tasks.

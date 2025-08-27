# avalonia_ui_study8
※ぜんぜんダメ  
やりたいこと  
* 一から Avalonia.Desktop と Avalonia.Browser で実行できる構成を作る


```sh
dotnet new globaljson --sdk-version 8.0.400 --roll-forward latestFeature
dotnet new gitignore
dotnet workload install wasm-tools

dotnet new sln -n DotNetStudy

dotnet new classlib -n DotNetStudy
dotnet sln add DotNetStudy
dotnet add DotNetStudy package Avalonia.Markup.Declarative --version 11.3.0-beta10
dotnet add DotNetStudy package Avalonia.Desktop
dotnet add DotNetStudy package Avalonia.Diagnostics
dotnet add DotNetStudy package Avalonia.Themes.Fluent
dotnet add DotNetStudy package Avalonia.Controls.DataGrid
dotnet add DotNetStudy package Microsoft.Extensions.DependencyInjection

dotnet new console -n DotNetStudy.Desktop
dotnet sln add DotNetStudy.Desktop
dotnet add DotNetStudy.Desktop package Avalonia.Markup.Declarative --version 11.3.0-beta10
dotnet add DotNetStudy.Desktop package Avalonia.Desktop
dotnet add DotNetStudy.Desktop package Avalonia.Diagnostics
dotnet add DotNetStudy.Desktop package Avalonia.Themes.Fluent
dotnet add DotNetStudy.Desktop package Avalonia.Controls.DataGrid
dotnet add DotNetStudy.Desktop package Microsoft.Extensions.DependencyInjection
dotnet add DotNetStudy.Desktop reference DotNetStudy

dotnet new console -n DotNetStudy.Browser
dotnet sln add DotNetStudy.Browser
dotnet add DotNetStudy.Browser package Avalonia.Markup.Declarative --version 11.3.0-beta10
dotnet add DotNetStudy.Browser package Avalonia.Browser
dotnet add DotNetStudy.Browser package Avalonia.Diagnostics
dotnet add DotNetStudy.Browser package Avalonia.Themes.Fluent
dotnet add DotNetStudy.Browser package Avalonia.Controls.DataGrid
dotnet add DotNetStudy.Browser package Microsoft.Extensions.DependencyInjection
dotnet add DotNetStudy.Browser reference DotNetStudy

dotnet add DotNetStudy.Browser package Avalonia.Fonts.Inter


```

DotNetStudy.Browser/DotNetStudy.Browser.csproj
変更前
```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
```
変更後
```xml
<Project Sdk="Microsoft.NET.Sdk.WebAssembly">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0-browser</TargetFramework>
    <AllowUnsafeBlocks>true</AllowUnsafeBlocks>
    <Nullable>enable</Nullable>
  </PropertyGroup>
```



```
dotnet run --project DotNetStudy.Desktop
```

```
dotnet run --project DotNetStudy.Browser
```
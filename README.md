<table align="center"><tr><td align="center" width="9999">
    <h1>Useful C# scripts</h1>
</td></tr></table>

---

## First configurations

1. Install .NET 10 (Latest Version) in this [Link](https://dotnet.microsoft.com/en-us/download/dotnet/10.0).
2. To run the scripts need to use the following command:

```shell
dotnet run <name-script>.cs
```

## Creating an Alias in Powershell

1. To verify the location of the Powershell file run the following command: `$PROFILE`.
2. Open the file in an text editor.
3. Add the following function inside the file.

```powershell
function control-hours {
  $filePath = (Get-ChildItem -Path "C:\Users\" -Recurse -Filter WorkTime.cs -ErrorAction SilentlyContinue | Select-Object -First 1).FullName

  if (-not $filePath) {
    Write-Host "File WorkTime.cs not found!" -ForegroundColor Red
    return
  }

  dotnet run $filePath
}

New-Alias ch control-hours
```
4. This code is going to look for the file `WorkTime.cs` into your computer and when found it's going to run with dotnet.

I'll let the complete example of the functions to copy and paste into your powershell configuration.

# GitHubTokenUrlBuilder

Windows Forms app for building an authenticated GitHub HTTPS clone URL.

## Features

- Token, Clone HTTPS URL, and optional Username fields
- Auto-detects the username from URLs like `https://github.com/owner/repo.git`
- Generates URLs in this format: `https://username:token@github.com/owner/repo.git`
- Copy and Clear buttons
- Custom Windows app icon

## Build

```powershell
dotnet build --configuration Release
```

## Publish Windows EXE

```powershell
dotnet publish --configuration Release --runtime win-x64 --self-contained true -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true --output .\publish\win-x64
```

## Run

```powershell
.\publish\win-x64\GitHubTokenUrlBuilder.exe
```

Keep GitHub tokens private. If a real token was shared in chat, revoke it and create a new one in GitHub.

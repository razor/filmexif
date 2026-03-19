# FilmEXIF

Film scanning EXIF metadata management tool.

## Features

- Support TIFF, JPEG, DNG image formats
- Manage scanner, camera, lens, film stock, and scanning software information
- Drag and drop folders to batch add EXIF metadata
- Auto-restore last selected configuration

## EXIF Field Mapping

| Field | EXIF Tag |
|-------|----------|
| Film Load Date | DateTimeOriginal |
| Film Scan Date | DateTimeDigitized |
| Camera Make/Model | Make/Model |
| Lens Make/Model | LensMake/LensModel |
| Film ISO | ISO |
| Scanning Software | ProcessingSoftware |
| Shot dates, development date, scanner info | ImageDescription |

## Requirements

- Windows 10 or Windows 11
- Requires exiftool.exe (place in app directory or system PATH)

## Download exiftool

Download the Windows version from https://exiftool.org/ and place `exiftool.exe` in the application directory.

## Build

```bash
dotnet build -c Release
```

Release version is located at `bin\Release\net9.0-windows\`

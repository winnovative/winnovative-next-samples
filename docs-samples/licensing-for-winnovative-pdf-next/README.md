# Licensing for Winnovative PDF Next

By default, the Winnovative PDF Next library runs in demo mode, which adds an evaluation message to the generated documents and images. To use the library in licensed mode, you need to install a license key in your application.

Source topic: https://www.winnovative-software.com/help/winnovative-pdf-next-dotnet/html/licensing-for-winnovative-pdf-next.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Setting the Global License Key | 3 |

## Sample1.cs: Setting the Global License Key

```csharp
// Set the license key received after purchase to use the converter in licensed mode.
// Leave it unset to use the library in demo mode.
Licensing.LicenseKey = "your-license-key";
```

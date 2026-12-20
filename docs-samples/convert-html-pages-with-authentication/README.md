# Convert HTML Pages with Authentication

The web page you want to convert might be protected by different types of authentication. The most common authentication methods are Integrated Windows Authentication, Forms Authentication and custom Login pages. Winnovative HTML to PDF Converter offers support for resolving all these types of authentication.

Source topic: https://www.winnovative-software.com/help/winnovative-pdf-next-dotnet/html/convert-html-pages-with-authentication.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Code Sample - Explicitly Set the Authentication Options | 11 |
| `Sample2.cs` | Code Sample - Explicitly Set the Forms Authentication Cookie | 6 |

## Sample1.cs: Code Sample - Explicitly Set the Authentication Options

```csharp
// Create the HTML to PDF converter
HtmlToPdfConverter htmlToPdfConverter = new HtmlToPdfConverter();
// Set authentication options
htmlToPdfConverter.AuthenticationOptions.Username = username;
htmlToPdfConverter.AuthenticationOptions.Password = password;

// Create the HTML to Image converter
HtmlToImageConverter htmlToImageConverter = new HtmlToImageConverter();
// Set authentication options
htmlToImageConverter.AuthenticationOptions.Username = username;
htmlToImageConverter.AuthenticationOptions.Password = password;
```

## Sample2.cs: Code Sample - Explicitly Set the Forms Authentication Cookie

```csharp
HtmlToPdfConverter htmlToPdfConverter = new HtmlToPdfConverter();

// Add the authentication cookie to request
htmlToPdfConverter.HttpRequestCookies.Add(AuthCookieName, AuthCookieValue);

htmlToPdfConverter.ConvertUrl(urlToConvert);
```

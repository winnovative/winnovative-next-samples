# Settings of the Winnovative PDF Next Self-hosted Service

The Winnovative PDF Next Self-hosted Service works without any configuration. This topic describes the settings you may want to change: the license key, the API keys, the address of the service and the pages it is allowed to load.

Source topic: https://www.winnovative-software.com/help/winnovative-pdf-next-dotnet/html/service-settings.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.sh` | How a Setting Is Given | 4 |
| `Sample2.json` | How a Setting Is Given | 5 |
| `Sample3.sh` | API Keys | 4 |
| `Sample4.sh` | HTTP API | 4 |

## Sample1.sh: How a Setting Is Given

```bash
docker run -d -p 127.0.0.1:8460:8460 \
    -e WINNOVATIVE_LICENSE_KEY=your-license-key \
    -e WINNOVATIVE_CONVERSION__ALLOWLOCALHOSTACCESS=true \
    winnovative/winnovative-next-service:21.4.1
```

## Sample2.json: How a Setting Is Given

```json
{
  "Network": { "Host": "0.0.0.0", "Port": 8460 },
  "Auth": { "ApiKeys": "your-api-key" },
  "Conversion": { "AllowLocalhostAccess": true }
}
```

## Sample3.sh: API Keys

```bash
docker run --rm winnovative/winnovative-next-service:21.4.1 genkey

# from the folder of an installed service
./winnovative-next-service genkey
```

## Sample4.sh: HTTP API

```bash
curl -X POST http://127.0.0.1:8460/convert/html \
  -H "Content-Type: application/json" \
  -d '{"html":"<h1>Hello World</h1>"}' \
  -o hello.pdf
```

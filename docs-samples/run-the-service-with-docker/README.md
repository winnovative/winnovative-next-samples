# Run the Winnovative PDF Next Self-hosted Service with Docker

This topic shows how to start the Winnovative PDF Next Self-hosted Service as a Docker container, on your development machine or on a server.

Source topic: https://www.winnovative-software.com/help/winnovative-pdf-next-dotnet/html/run-the-service-with-docker.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.sh` | Start the Container | 4 |
| `Sample2.sh` | Start the Container | 1 |
| `Sample3.sh` | Serve Other Machines | 7 |
| `Sample4.yml` | Use Docker Compose | 10 |

## Sample1.sh: Start the Container

```bash
docker run -d --name winnovative \
    -p 127.0.0.1:8460:8460 \
    -e WINNOVATIVE_LICENSE_KEY=your-license-key \
    winnovative/winnovative-next-service:21.4.1
```

## Sample2.sh: Start the Container

```bash
curl http://127.0.0.1:8460/version
```

## Sample3.sh: Serve Other Machines

```bash
docker run --rm winnovative/winnovative-next-service:21.4.1 genkey

docker run -d --name winnovative \
    -p 8460:8460 \
    -e WINNOVATIVE_LICENSE_KEY=your-license-key \
    -e WINNOVATIVE_API_KEYS=your-api-key \
    winnovative/winnovative-next-service:21.4.1
```

## Sample4.yml: Use Docker Compose

```yaml
services:
  winnovative:
    image: winnovative/winnovative-next-service:21.4.1
    environment:
      WINNOVATIVE_LICENSE_KEY: your-license-key

  app:
    build: .
    depends_on:
      - winnovative
```

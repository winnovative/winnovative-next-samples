docker run --rm winnovative/winnovative-next-service:21.1.0 genkey

docker run -d --name winnovative \
    -p 8460:8460 \
    -e WINNOVATIVE_LICENSE_KEY=your-license-key \
    -e WINNOVATIVE_API_KEYS=your-api-key \
    winnovative/winnovative-next-service:21.1.0

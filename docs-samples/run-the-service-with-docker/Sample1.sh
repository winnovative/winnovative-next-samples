docker run -d --name winnovative \
    -p 127.0.0.1:8460:8460 \
    -e WINNOVATIVE_LICENSE_KEY=your-license-key \
    winnovative/winnovative-next-service:21.1.0

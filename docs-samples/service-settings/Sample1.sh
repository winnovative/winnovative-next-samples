docker run -d -p 127.0.0.1:8460:8460 \
    -e WINNOVATIVE_LICENSE_KEY=your-license-key \
    -e WINNOVATIVE_CONVERSION__ALLOWLOCALHOSTACCESS=true \
    winnovative/winnovative-next-service:21.1.0

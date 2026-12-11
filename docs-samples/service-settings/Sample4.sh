curl -X POST http://127.0.0.1:8460/convert/html \
  -H "Content-Type: application/json" \
  -d '{"html":"<h1>Hello World</h1>"}' \
  -o hello.pdf

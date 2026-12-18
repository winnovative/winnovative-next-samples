$optimizer = new PdfOptimizer();
$optimizer->optimizeFileToFile('merged.pdf', 'merged-small.pdf');
echo $optimizer->getResult()->optimizedSize;

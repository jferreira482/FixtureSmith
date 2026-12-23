# Text reader for the web app

These files let the web app read manuals in the browser, on the device, without sending anything online. They are loaded only when someone reads a manual.

| Files | Project | Version | Licence |
|---|---|---|---|
| `tesseract.min.js`, `worker.min.js` | [tesseract.js](https://github.com/naptha/tesseract.js) | 7.0.0 | Apache-2.0, see `LICENSE-tesseract.js.txt` |
| `core/*.wasm.js` | [tesseract.js-core](https://github.com/naptha/tesseract.js-core) (Tesseract OCR compiled to WebAssembly) | 6.1.2 | Apache-2.0, see `LICENSE-tesseract-core.txt` |
| `lang/eng.traineddata.gz`, `lang/por.traineddata.gz` | [tessdata_best](https://github.com/tesseract-ocr/tessdata_best) (integer version from `@tesseract.js-data`) | 4.0.0 | Apache-2.0 |
| `pdf.min.js`, `pdf.worker.min.js` | [PDF.js](https://github.com/mozilla/pdf.js) | 3.11.174 | Apache-2.0, see `LICENSE-pdf.js.txt` |

The files are copied unchanged from the npm packages `tesseract.js`, `tesseract.js-core`, `@tesseract.js-data/eng`, `@tesseract.js-data/por` and `pdfjs-dist`. To update them, install those packages and copy the same files here.

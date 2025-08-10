from flask import Flask, send_from_directory
import os 

app = Flask(__name__)

SIGNATURE_FOLDER = os.path.dirname(os.path.abspath(__file__))

@app.route('/signatures.txt')
def serve_signatures():
    return send_from_directory(SIGNATURE_FOLDER, 'signatures.txt', as_attachment=True)

if __name__ == '__main__':
    app.run(host='0.0.0.0', port=5000)
import hashlib
import requests
import os
import sys
import time

# ===== 1. Ambil path dari argumen =====
if len(sys.argv) < 2:
    print("❌ Path file belum diberikan.")
    exit()

file_path = sys.argv[1]

if not os.path.isfile(file_path):
    print("❌ File tidak ditemukan! Periksa kembali path-nya.")
    exit()

# ===== 2. Fungsi untuk hitung hash SHA256 =====
def get_file_hash(file_path):
    sha256_hash = hashlib.sha256()
    with open(file_path, "rb") as f:
        for byte_block in iter(lambda: f.read(4096), b""):
            sha256_hash.update(byte_block)
    return sha256_hash.hexdigest()

# ===== 3. Fungsi untuk cek ke VirusTotal berdasarkan hash =====
def check_hash_virustotal(file_hash, api_key):
    url = f"https://www.virustotal.com/api/v3/files/{file_hash}"
    headers = {
        "x-apikey": api_key
    }
    response = requests.get(url, headers=headers)

    if response.status_code == 200:
        data = response.json()
        stats = data["data"]["attributes"]["last_analysis_stats"]
        return stats["malicious"]
    elif response.status_code == 404:
        return None  # hash not found
    else:
        print("❌ Gagal akses API (hash):", response.status_code)
        return None

# ===== 4. Fungsi untuk upload file ke VirusTotal =====
def upload_file_to_virustotal(file_path, api_key):
    url = "https://www.virustotal.com/api/v3/files"
    headers = {
        "x-apikey": api_key
    }
    files = {
        "file": (os.path.basename(file_path), open(file_path, "rb"))
    }
    response = requests.post(url, headers=headers, files=files)

    if response.status_code == 200:
        data = response.json()
        analysis_id = data["data"]["id"]
        return analysis_id
    else:
        print("❌ Gagal upload file:", response.status_code)
        return None

# ===== 5. Cek hasil analisis berdasarkan ID upload =====
def get_analysis_result(analysis_id, api_key):
    url = f"https://www.virustotal.com/api/v3/analyses/{analysis_id}"
    headers = {
        "x-apikey": api_key
    }

    for attempt in range(5):  # coba max 5 kali polling
        time.sleep(5)  # tunggu 5 detik
        response = requests.get(url, headers=headers)
        if response.status_code == 200:
            data = response.json()
            status = data["data"]["attributes"]["status"]
            if status == "completed":
                stats = data["data"]["attributes"]["stats"]
                return stats["malicious"]
        else:
            print("❌ Gagal akses API (analysis):", response.status_code)
            break
    return None

# ===== 6. Simpan ke signature.txt jika terdeteksi virus =====
def simpan_ke_signature(hash_value, filepath="signature.txt"):
    with open(filepath, "a") as f:
        f.write(hash_value + "\n")
    print("Hash disimpan ke signature.txt")  # Teks tanpa simbol Unicode

# ===== MAIN =====
api_key = "cd0971ed1f6c43109711e2ba692cd480514c273d52754e937c274c11dd5dd411"

file_hash = get_file_hash(file_path)
print(f"Hash SHA256: {file_hash}")

# Cek apakah file sudah ada di VirusTotal
detections = check_hash_virustotal(file_hash, api_key)

if detections is None:
    print("Hash belum ada di VirusTotal. Mengunggah file...")
    analysis_id = upload_file_to_virustotal(file_path, api_key)
    if analysis_id:
        print("Menunggu hasil analisis...")
        detections = get_analysis_result(analysis_id, api_key)

# Menangani hasil deteksi virus
if detections is not None:
    if detections > 0:
        print("Virus Detected")  # Tidak menggunakan simbol emoji
        simpan_ke_signature(file_hash)
    else:
        print("Safe File")  # Tidak menggunakan simbol emoji
else:
    print("Gagal mendapatkan hasil analisis.")

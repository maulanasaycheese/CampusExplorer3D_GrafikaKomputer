# ITS Campus Explorer 3D

Starter project final project Grafika Komputer ITS menggunakan Unity 3D.

## Fitur yang disediakan
- Objek 3D: tiga gedung kampus, pepohonan, bangku, tiang lampu, dan collectible.
- Transformasi: posisi, rotasi, dan skala objek.
- Kamera orang ketiga sederhana dan navigasi mouse.
- Lighting: Directional Light dan Point Light.
- Material dengan warna berbeda.
- Animasi collectible berputar dan melayang.
- Interaksi keyboard (WASD, E, ESC) dan mouse.
- UI penghitung collectible, pesan interaksi, dan petunjuk.

## Cara menggunakan
1. Buat project baru Unity 3D (Unity 6 direkomendasikan).
2. Salin folder `Assets` dari paket ini ke root project Unity.
3. Pastikan folder `Assets/Scenes` tersedia. Jika belum, buat folder tersebut.
4. Tunggu Unity selesai mengimpor script.
5. Pada menu Unity pilih `ITS Campus Explorer > Build Demo Scene`.
6. Buka `Assets/Scenes/ITS_Campus_Explorer.unity` jika belum terbuka.
7. Tekan tombol Play.

## Kontrol
- W, A, S, D: bergerak.
- Mouse: mengarahkan pandangan.
- E: membaca informasi objek yang ditatap.
- ESC: melepas kunci kursor.
- Klik kiri: mengunci kursor kembali.

## Catatan teknis
- Script menggunakan Unity's legacy Input Manager (`Input.GetAxis`). Jika project disetel hanya ke New Input System, buka Project Settings > Player > Active Input Handling, lalu pilih `Both` atau `Input Manager (Old)`.
- Scene dibuat melalui menu Editor agar objek demo dapat dibangkitkan otomatis.
- Jika Unity menampilkan peringatan API usang pada `FindObjectsByType` atau UI Text, peringatan tersebut tidak selalu menghalangi proyek berjalan.
- Proyek ini adalah starter yang perlu diuji dan disesuaikan pada instalasi Unity masing-masing.

## Pengembangan lanjutan yang disarankan
- Ganti primitive dengan model 3D kampus buatan sendiri atau aset bebas lisensi.
- Tambahkan tekstur, suara, menu utama, dan kondisi menang.
- Uji collision dan jarak interaksi di beberapa resolusi.
- Cantumkan sumber semua aset eksternal pada laporan.

## Penggunaan AI
ChatGPT digunakan sebagai alat bantu penyusunan struktur awal proyek dan contoh script. Anggota kelompok wajib memahami, menguji, dan mampu menjelaskan seluruh kode yang digunakan.

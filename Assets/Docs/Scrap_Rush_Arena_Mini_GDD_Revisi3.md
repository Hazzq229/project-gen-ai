# Mini Game Design Document: Scrap Rush Arena

## 1. Executive Summary

**Genre:** Arcade Racing + Vehicle Fighting

**Platform:** PC / Steam

**Game Engine:** Unity 6

**Target Audiens:**

- Penggemar arcade racing dengan kontrol sederhana dan tempo permainan cepat.
    
- Pemain yang menyukai pertarungan kendaraan dan pengambilan keputusan berbasis timing.
    
- Pemain yang menyukai tantangan risk-reward, menghindari serangan, menyalip lawan, dan mengejar skor tinggi.
    

**High Concept:**

Sekelompok mekanik nekat mengikuti turnamen balap di gurun pasca-apokaliptik dengan kendaraan rakitan yang dimodifikasi menjadi mesin duel non-gore. Pemain harus menyalip lawan, menghindari serangan kendaraan, dan menghancurkan musuh untuk memperoleh boost demi menjadi yang pertama mencapai garis finis.

**Core Experience:**

Pengalaman balapan arkade top-down 2D dengan sesi singkat sekitar tiga menit. Tantangan utama berasal dari pengendalian kecepatan, penempatan kendaraan secara horizontal, timing menghindar, serta keputusan untuk menyalip atau menghancurkan lawan demi memperoleh keuntungan.

## 2. Gameplay & Mechanics

### 2.1. Struktur Scene dan Flow Permainan

Permainan menggunakan satu scene utama yang memuat area gameplay dan beberapa overlay UI. Pergantian menu dilakukan melalui perubahan state permainan, bukan dengan berpindah ke scene terpisah untuk setiap menu.

**State permainan:**

- **Main Menu:** Permainan berada dalam kondisi pause sebelum balapan dimulai. Overlay menampilkan logo _Scrap Rush Arena_, tombol Play, dan tombol Credits di kiri bawah layar.
    
- **Credits:** Overlay credits ditampilkan di atas scene yang masih dalam kondisi pause. UI Main Menu dinonaktifkan sementara, lalu tombol Back mengembalikan pemain ke Main Menu.
    
- **Starting Countdown:** Balapan memasuki fase persiapan dengan aba-aba start. Input gas sudah dapat dibaca, tetapi kendaraan belum boleh bergerak.
    
- **Gameplay:** Kendaraan bergerak, lawan beraksi, pemain dapat menyerang dan menghindar, serta seluruh sistem balapan dan HUD aktif.
    
- **Game Over:** Gameplay dihentikan dan scene dipause pada kondisi terakhir. Overlay menampilkan hasil menang atau kalah, posisi akhir, skor, tombol Restart, dan tombol Main Menu.
    

**Flow permainan:**

Main Menu → Play → Starting Countdown → Gameplay → Game Over → Restart atau Main Menu.

Tombol Restart memulai ulang balapan dari kondisi awal, termasuk HP, skor, boost, timer, posisi lawan, dan status AI. Tombol Main Menu mengembalikan tampilan ke overlay Main Menu dengan gameplay dipause.

### 2.2. Starting Countdown

Sebelum balapan dimulai, permainan menampilkan aba-aba start berupa teks yang muncul dan menghilang secara bertahap (_fade in/out_), misalnya:

`3 → 2 → 1 → GO!`

Selama countdown, kendaraan pemain tidak dapat bergerak meskipun tombol gas ditekan. Namun, input gas tetap dibaca oleh sistem.

- Jika tombol W sudah ditekan sebelum GO!, kendaraan mulai berakselerasi ketika countdown selesai.
    
- Jika pemain baru menekan W setelah GO!, akselerasi dimulai sesuai waktu input tersebut.
    
- Jika pemain tidak menekan W, kendaraan tetap diam.
    
- Setelah GO!, kendaraan mengikuti sistem akselerasi dan inersia normal.
    

Pemain memulai balapan sendiri tanpa menunggu atau melakukan sinkronisasi start dengan kendaraan lawan.

### 2.3. Gameplay Loop

Loop utama permainan adalah:

1. Pemain berpacu di sirkuit.
    
2. Pemain bertemu dan mengenali jenis lawan.
    
3. Pemain memilih untuk menyerang, menghindar, atau menyalip.
    
4. Pemain memperoleh reward dari menghancurkan lawan.
    
5. Pemain menggunakan keuntungan tersebut untuk melanjutkan balapan.
    
6. Pemain mencapai garis finis sebelum batas waktu berakhir.
    

Loop ini berulang hingga pemain mencapai kondisi menang atau kalah.

### 2.4. Objektif Permainan

**Objektif utama:** Mencapai garis finis pada posisi pertama. Posisi pemain ditampilkan pada HUD dalam format posisi sekarang/jumlah pebalap.

Pemain dapat melewati lawan biasa dengan menyalipnya secara horizontal. Lawan tipe penyerang wajib dikalahkan sebelum pemain dapat melanjutkan progress melewati posisi lawan tersebut.

**Objektif sampingan:** Mendapatkan skor setinggi mungkin dengan menyerang dan menghancurkan kendaraan lawan.

**Kondisi menang:**

- Pemain melewati garis finis dengan status sebagai pebalap pertama.
    

**Kondisi kalah:**

- Pemain melewati garis finis pada posisi selain pertama.
    
- HP kendaraan pemain mencapai nol sehingga kendaraan hancur.
    
- Batas waktu balapan berakhir dan posisi pemain tidak memenuhi syarat kemenangan.
    

Jumlah pebalap ditetapkan sebanyak **5 kendaraan, termasuk pemain** sebagai titik awal desain. Dengan sesi sekitar tiga menit, jumlah ini memberi ruang bagi beberapa interaksi tanpa membuat lintasan terlalu padat. Jumlah tersebut perlu divalidasi melalui playtesting.

### 2.5. Sistem Progress, Scrolling Lintasan, dan Timer

Balapan menggunakan **lintasan lurus dengan jarak finis tetap** dan batas waktu sekitar tiga menit. Jalan tidak dibuat sebagai satu lintasan panjang yang terus memanjang; visual jalan disimulasikan dengan mengulang beberapa segmen lingkungan secara vertikal.

**Scrolling lintasan**

- Kendaraan pemain berada relatif tetap di area bawah-tengah layar. Kamera tidak perlu mengikuti kendaraan secara vertikal.
- Dua atau tiga segmen jalan yang dapat disambungkan disiapkan sebagai objek berulang. Ketika satu segmen keluar dari bagian bawah layar, segmen tersebut dipindahkan ke atas segmen yang sedang tampil.
- Jalan, marka, dan dekorasi yang memang harus tampak bergerak mengikuti kecepatan maju efektif balapan. Dekorasi latar dapat menggunakan kecepatan lebih rendah jika diperlukan untuk memberi variasi visual.
- Kecepatan scrolling bukan sumber data utama progress balapan. Scrolling hanya merepresentasikan gerakan maju yang dihitung oleh sistem balapan.
- Saat progress pemain benar-benar tertahan oleh Spike Raider, scrolling jalan yang merepresentasikan gerak maju pemain juga harus berhenti atau dikurangi sesuai aturan tersebut. Jangan membiarkan jalan terus bergerak penuh sementara progress internal pemain dibekukan, karena hal itu akan membuat visual dan logika balapan tidak konsisten.

**Progress balapan**

`RaceManager` menyimpan data balapan secara terpisah dari posisi sprite:

- `finishDistance`: jarak total yang harus ditempuh untuk mencapai finis.
- `playerProgress`: jarak tempuh internal pemain.
- `opponentProgress`: jarak tempuh internal setiap lawan.
- `raceTimer`: waktu yang tersisa.
- `currentPosition`: posisi balapan yang dihitung dari progress seluruh pebalap.

Progress bertambah berdasarkan kecepatan maju efektif masing-masing kendaraan dan waktu yang berlalu, bukan berdasarkan posisi vertikal sprite. Secara konseptual:

`progress += effectiveForwardSpeed × deltaTime`

Posisi horizontal pemain digunakan untuk menentukan perpindahan jalur dan peluang menyalip, bukan untuk menghitung jarak tempuh. Untuk prototipe, sistem dapat memakai satuan jarak abstrak selama konsisten antara pemain, lawan, spawn, dan garis finis.

**Timer dan penentuan hasil**

- Timer mulai berjalan ketika countdown selesai dan status permainan berubah menjadi Gameplay.
- Jika pemain mencapai `finishDistance` lebih dahulu sebelum timer habis, hasil ditentukan dari urutan finis.
- Jika timer habis sebelum pemain mencapai finis, balapan dihentikan dan hasil ditentukan berdasarkan progress masing-masing pebalap saat itu.
- Jika HP pemain mencapai nol, permainan langsung berakhir dengan status kalah.
- Jika dua pebalap memiliki progress yang sama, gunakan aturan pemecah seri yang konsisten, misalnya membandingkan waktu pencapaian progress tersebut atau mempertahankan urutan yang telah ditetapkan sistem. Jangan menentukan hasil secara acak.

HUD menampilkan progress relatif menuju finis, sedangkan `RaceManager` tetap menjadi sumber data untuk jarak dan posisi sebenarnya.

### 2.6. Mekanik Dasar: Driving

Kontrol kendaraan dirancang sederhana, tetapi memiliki inersia agar pemain perlu mengatur momentum kendaraan.

|Input|Fungsi|
|---|---|
|W|Gas|
|S|Rem|
|A|Bergerak ke kiri|
|D|Bergerak ke kanan|
|B|Mengaktifkan boost|

**Gas dan rem**

- Menahan W meningkatkan kecepatan hingga batas maksimum normal kendaraan.
    
- Menahan S mengurangi kecepatan hingga kendaraan berhenti.
    
- Menekan W dan S bersamaan membuat kendaraan melambat hingga berhenti.
    
- Melepaskan W atau S tidak langsung menghilangkan pengaruh percepatan atau perlambatan. Kecepatan berangsur kembali menuju nol sesuai parameter perlambatan kendaraan.
    
- Kecepatan tidak terus bertambah meskipun W ditahan setelah mencapai batas maksimum.
    

Kecepatan ditampilkan pada speedometer HUD. Nilai percepatan, perlambatan, kecepatan maksimum, dan tingkat inersia ditentukan melalui pengujian agar kontrol tetap responsif.

**Gerakan horizontal**

Menahan A atau D menggeser kendaraan ke kiri atau kanan untuk mengatur posisi terhadap lawan. Ketika input dilepas, posisi horizontal kendaraan dipertahankan tanpa inersia lateral.

Gerakan horizontal dibatasi oleh lebar lintasan agar kendaraan tidak keluar dari area permainan.

### 2.7. Mekanik Dasar: Serangan Pemain

Pemain dapat menyerang seluruh jenis lawan dengan melakukan input ganda pada tombol arah.

**Input serangan:** Menekan A atau D dua kali dalam jendela waktu singkat (_double tap_).

**Syarat serangan berhasil:**

- Target berada dalam jarak horizontal tertentu dari kendaraan pemain.
    
- Target berada pada area serang yang valid.
    
- Serangan tidak sedang dalam masa cooldown.
    

Serangan mengurangi HP lawan dan menambahkan skor pemain. Jumlah kerusakan dan skor ditentukan berdasarkan parameter tiap jenis lawan.

Jika tidak ada lawan dalam jangkauan, serangan tidak menghasilkan kerusakan. Serangan juga tidak dapat digunakan terus-menerus karena memiliki cooldown selama beberapa detik.

Mekanik ini mengharuskan pemain mendekati lawan sebelum menyerang. Pemain perlu mengatur posisi horizontal sambil tetap mengendalikan kecepatan kendaraan.

### 2.8. Mekanik Duel Kendaraan: Dodge dan Counterattack

Mekanik parry pada konsep awal diubah menjadi **dodge serangan kendaraan**. Pemain menghindari serangan pada timing yang tepat, kemudian memanfaatkan fase recovery lawan untuk melakukan serangan balasan.

**Player Verbs:** Attack, Dodge, Counterattack.

**Alur interaksi:**

Mendekati lawan → Mengenali tanda serangan → Menghindar pada timing yang tepat → Lawan memasuki recovery → Menyerang balik atau melewati lawan.

**Jenis serangan lawan saat ini**

Spike Raider mengeluarkan gerigi dari ban kendaraannya. Jika serangan mengenai pemain, kendaraan pemain kehilangan 1 HP. Serangan ditandai melalui perubahan sprite dan/atau efek visual yang jelas sebelum gerigi aktif.

**Sistem deteksi dan fase AI**

Spike Raider memulai serangan ketika pemain berada dalam jangkauan yang ditentukan melalui raycast atau pemeriksaan jarak yang sesuai dengan tata letak lintasan. Raycast digunakan untuk membantu menentukan apakah pemain berada pada area serang yang valid; ia bukan pengganti aturan fase AI.

AI menggunakan tiga fase utama:

- **Wind-up:** Lawan mengubah sprite ke pose bersiap. Fase ini berlangsung cukup lama agar pemain dapat membaca ancaman.
- **Attack:** Gerigi ban dikeluarkan dan serangan diperiksa. Keberhasilan serangan ditentukan dari posisi pemain ketika hitbox atau area serang aktif.
- **Recovery:** Lawan tidak dapat memulai serangan baru selama beberapa saat. Fase ini memberi kesempatan untuk melakukan counterattack atau melewati lawan setelah penghalang dinonaktifkan.

Jika pemain mulai menghindar saat wind-up tetapi kembali masuk ke area serang ketika attack aktif, pemain tetap dapat terkena serangan. Sebaliknya, dodge berhasil jika posisi pemain berada di luar area serang pada saat serangan diperiksa. Pemain yang gagal menghindar kehilangan 1 HP.

**Counterattack**

Setelah serangan selesai dan lawan memasuki recovery, pemain mendapat kesempatan untuk menyerang balik. Serangan balasan tetap mengikuti aturan jangkauan, input, damage, dan cooldown serangan pemain. Recovery tidak otomatis memberikan damage kepada lawan; pemain tetap harus melakukan serangan yang valid.

**Pembatasan progress oleh Spike Raider**

Spike Raider bertindak sebagai penghalang progres balapan. Ketika pemain mendekati Spike Raider yang masih aktif, `RaceManager` membatasi `playerProgress` agar tidak melewati progress penghalang tersebut. Batas ini didasarkan pada data progress balapan, bukan semata-mata jarak antara sprite.

- Pemain masih dapat bergerak ke kiri atau kanan, menghindar, dan menyerang selama terhalang.
- Selama penghalang aktif, kecepatan maju efektif pemain dan scrolling lintasan harus mengikuti aturan blockade yang sama. Ini mencegah pemain terlihat melewati lawan sementara progress internalnya berhenti.
- Setelah HP Spike Raider mencapai nol, blockade dinonaktifkan dan progress pemain kembali bertambah normal.
- Penghancuran Spike Raider memberikan skor lebih besar daripada penghancuran Scavenger Racer.

Aturan blockade ini adalah aturan gameplay abstrak, bukan tabrakan fisik yang mendorong sprite. Karena itu, implementasi perlu memisahkan gerak horizontal, progress balapan, dan scrolling visual.

### 2.9. Jenis Lawan dan Rencana Encounter

Permainan menggunakan dua jenis kendaraan lawan.

**Lawan Biasa — Scavenger Racer**

- Kendaraan balap rakitan dengan desain sederhana.
- Tidak memiliki serangan yang dapat merusak pemain.
- Dapat disalip secara langsung.
- Dapat diserang dan dihancurkan untuk memperoleh skor dan boost.
- Progress lawan tetap dihitung oleh `RaceManager`, sekalipun sprite-nya telah keluar dari area kamera, sampai sistem balapan menentukan bahwa lawan tersebut sudah selesai atau tidak lagi relevan.

**Lawan Penyerang — Spike Raider**

- Kendaraan dengan gerigi mekanis pada ban yang digunakan untuk menyerang.
- Memiliki AI berbasis deteksi jarak dan fase wind-up, attack, serta recovery.
- Wajib dikalahkan untuk membuka progress balapan ketika menjadi penghalang aktif.
- Memiliki HP, sprite fase serangan, dan reward yang berbeda dari lawan biasa.
- Memberikan skor lebih besar ketika dihancurkan.

Kedua jenis lawan harus memiliki siluet yang mudah dibedakan dari tampilan top-down.

**Spawn berdasarkan jarak**

Lawan tidak dimunculkan berdasarkan interval waktu saja. `OpponentSpawner` menggunakan jarak balapan yang telah ditetapkan pada data encounter. Dengan cara ini, kemunculan lawan tetap terkait dengan progress balapan meskipun pemain menggunakan rem atau boost.

Setiap data encounter setidaknya memuat:

- `spawnDistance`: jarak balapan ketika lawan dijadwalkan muncul.
- `enemyType` atau prefab lawan.
- `horizontalLane`: posisi horizontal awal.
- `forwardSpeed`: kecepatan maju lawan.
- `health`: HP awal lawan.
- `scoreReward`: skor saat lawan dihancurkan.
- `isProgressBlocker`: apakah lawan dapat membatasi progress pemain.

Spawner harus memastikan lawan tidak muncul terlalu dekat dengan pemain atau bertumpuk dengan lawan lain. Jarak aman, posisi horizontal, dan jumlah lawan aktif perlu divalidasi melalui playtesting. Untuk prototipe, objek dapat dihancurkan setelah tidak diperlukan; object pooling dapat ditambahkan jika jumlah spawn atau biaya pembuatan objek menjadi masalah.

**Contoh susunan encounter prototipe**

Berikut contoh urutan enam encounter awal. Ini adalah susunan uji, bukan angka final; jarak spawn harus disesuaikan dengan panjang lintasan, kecepatan kendaraan, dan target sesi sekitar tiga menit.

|Urutan|Jenis lawan|Tujuan desain|
|---|---|---|
|1|Scavenger Racer|Memperkenalkan lawan yang dapat disalip atau dihancurkan.|
|2|Scavenger Racer|Memberi kesempatan menguji serangan dan reward.|
|3|Spike Raider|Memperkenalkan serangan gerigi dan aturan blockade.|
|4|Scavenger Racer|Memberi jeda dari duel wajib dan kesempatan mengumpulkan boost.|
|5|Spike Raider|Menguji penggunaan dodge dan counterattack setelah pemain memahami mekanik.|
|6|Scavenger Racer|Memberi interaksi terakhir sebelum finis.|

Kecepatan maju lawan dan progress balapannya dikelola secara terpisah dari posisi visual. Secara konseptual, perbedaan kecepatan maju menentukan perubahan jarak relatif:

`relativeSpeed = playerEffectiveForwardSpeed - opponentForwardSpeed`

Nilai ini membantu menentukan apakah lawan secara relatif mendekat atau tertinggal di layar. Namun, `RaceManager` tetap menjadi sumber kebenaran untuk progress dan posisi balapan.

### 2.10. Sistem Health dan Kerusakan

Pemain dan lawan memiliki HP dalam bentuk bilangan bulat dengan nilai maksimum 3.

|Entitas|HP Awal|
|---|---|
|Pemain|3|
|Scavenger Racer|1–2|
|Spike Raider|1–2|

HP pemain selalu dimulai dari 3. HP lawan ditentukan berdasarkan konfigurasi jenis lawan atau variasi individu.

Setiap serangan yang berhasil mengurangi HP sesuai nilai kerusakannya. Ketika HP mencapai nol, kendaraan dianggap hancur.

**Ketika pemain hancur:**

- Permainan langsung berakhir dengan status kalah.
    
- Kendaraan tidak dapat bergerak atau melakukan aksi lain.
    
- Game Over ditampilkan.
    

**Ketika lawan hancur:**

- Kendaraan berhenti dan menampilkan sprite atau efek hancur.
    
- Lawan tidak lagi dapat menyerang atau menghalangi progress.
    
- Pemain memperoleh skor dan satu unit boost, selama kapasitas boost belum penuh.
    

Perubahan HP ditampilkan melalui indikator HP. Kendaraan yang terkena serangan mengalami efek flashing merah untuk memberikan umpan balik visual.

### 2.11. Mekanik Boost

Boost merupakan reward yang diperoleh ketika pemain menghancurkan kendaraan lawan.

**Input:** B.

**Aturan sistem:**

- Boost dapat disimpan hingga maksimum 3 unit.
    
- Setiap kendaraan lawan yang dihancurkan memberikan 1 unit boost.
    
- Boost dapat diaktifkan dengan menekan B ketika pemain memiliki setidaknya satu unit.
    
- Aktivasi mengurangi persediaan boost sebanyak satu unit.
    
- Boost meningkatkan kecepatan maksimum sementara hingga sekitar 150% dari batas kecepatan normal.
    
- Kendaraan tetap membutuhkan input gas W untuk berakselerasi selama boost berlangsung.
    
- Efek boost ditampilkan melalui sprite atau efek asap biru dari knalpot.
    
- Setelah durasi boost habis, batas kecepatan kembali ke nilai normal.
    

Jika pemain menghancurkan lawan ketika persediaan boost sudah penuh, reward boost tambahan tidak disimpan. Reward skor tetap diberikan.

Parameter durasi, percepatan boost, dan batas kecepatannya harus dapat diatur melalui konfigurasi agar mudah diseimbangkan.

### 2.12. HUD dan Penempatan UI

HUD dirancang untuk memberikan informasi penting tanpa menghalangi pandangan pemain terhadap lintasan.

**Bagian atas layar:**

- **Posisi balapan:** Sudut kiri atas, menampilkan posisi pemain saat ini dan jumlah pebalap, misalnya `1/5`.
    
- **Progress menuju finis:** Bagian atas tengah, berupa garis vertikal dengan ikon Start, Finish, dan ikon kendaraan pemain yang menunjukkan posisi progress relatif terhadap jarak balapan.
    
- **Timer:** Sudut kanan atas, menampilkan waktu tersisa.
    

**Bagian bawah layar:**

- **Speedometer:** Sudut kiri bawah, menampilkan kecepatan kendaraan pemain dalam angka besar.
    
- **HP:** Bagian bawah tengah atau kiri-tengah, berupa tiga ikon indikator yang menunjukkan jumlah HP tersisa.
    
- **Boost:** Sudut kanan bawah, menampilkan ikon boost bertema NOS/N₂O dan angka persediaan `0–3`.
    
- **Skor:** Di atas atau berdekatan dengan indikator boost, menampilkan total skor pemain.
    

Seluruh elemen menggunakan gaya pixel art dengan ukuran teks yang mudah dibaca. HUD tidak boleh menutupi kendaraan, lawan, atau tanda serangan yang penting bagi pengambilan keputusan.

### 2.13. Game Over UI

Game Over ditampilkan sebagai overlay di atas scene gameplay yang dipause pada state terakhir.

**Jika menang:**

- Teks kemenangan, misalnya `YOU WIN!`.
    
- Posisi akhir pemain.
    
- Skor akhir.
    
- Tombol Restart.
    
- Tombol Main Menu.
    

**Jika kalah:**

- Teks kekalahan, misalnya `YOU LOSE!`.
    
- Posisi akhir jika masih relevan.
    
- Skor akhir.
    
- Tombol Restart.
    
- Tombol Main Menu.
    

Game Over tidak menghapus kondisi terakhir scene sebelum hasil ditampilkan. Namun, ketika Restart dipilih, seluruh sistem balapan diinisialisasi kembali.

## 3. World & Entities

### 3.1. Latar Belakang Cerita

Setelah peradaban runtuh akibat bencana besar, gurun menjadi medan perebutan sumber daya. Para mekanik membangun kendaraan dari barang bekas dan mengikuti Scrap Rush Arena, sebuah turnamen berbahaya demi mendapatkan Scrap, reputasi, dan kesempatan membangun kembali hidup mereka.

Arena balapan menjadi tempat bagi para pengemudi untuk menguji kemampuan, mempertaruhkan kendaraan, dan memperoleh sumber daya dari lawan yang berhasil dikalahkan.

### 3.2. NPC Pendamping: Rika “Wrench” Vega

**Peran:** Mekanik dan Navigator.

**Keahlian mekanik:** Tinggi.

**Kesadaran medan:** Tinggi.

Rika merupakan mekanik yang membantu pemain memahami kondisi kendaraan dan situasi balapan. Ia memiliki pengetahuan mengenai kendaraan rakitan, karakteristik lawan, dan pemanfaatan sumber daya.

Kemampuan khusus yang direncanakan pada konsep awal adalah _Quick Repair_, yang memulihkan sebagian performa kendaraan setelah pemain melakukan parry beruntun.

Untuk cakupan versi awal, kemampuan Quick Repair belum termasuk sistem gameplay aktif karena mekanik parry beruntun tidak digunakan. Rika dapat diperkenalkan melalui dialog, tutorial, atau informasi pendukung di menu tanpa menambah kompleksitas mekanik utama.

### 3.3. Musuh Utama: Iron Maw

**Julukan:** Raja Arena dan Penguasa Konvoi.

**Armor:** Sangat tinggi.

**Kecepatan:** Sedang.

**Stabilitas:** Sangat tinggi.

Iron Maw merupakan tokoh antagonis yang menguasai arena dan konvoi kendaraan di gurun. Ia mengandalkan kendaraan berlapis baja serta serangan yang mengganggu jalur balapan.

Kemampuan khusus pada konsep awal adalah _Scrap Storm_, yang melemparkan komponen kendaraan ke lintasan. Kemampuan ini belum menjadi bagian dari cakupan gameplay versi awal karena sistem rintangan proyek difokuskan pada interaksi kendaraan, serangan gerigi ban, dan dodge.

Iron Maw dapat dipertahankan sebagai elemen naratif atau calon boss untuk pengembangan berikutnya. Implementasi boss khusus membutuhkan desain fase pertarungan, perilaku AI, dan aturan kemenangan tersendiri.

## 4. Visual Direction

### 4.1. Visual dan Referensi Kamera

Perspektif visual mengacu pada game arkade klasik _Road Fighter_ (1984) dan _Bump 'N' Jump_ (1982), dengan pendekatan **top-down 2D, viewport portrait 360 × 640, dan lintasan yang bergulir secara vertikal**.

Kendaraan pemain dilihat dari atas. Lawan dan rintangan muncul dari bagian atas layar, bergerak mendekati pemain, kemudian keluar dari bagian bawah layar setelah dilewati.

Pendekatan ini menghindari kebutuhan pseudo-3D dan berfokus pada:

- Keterbacaan posisi kendaraan.
    
- Pengaturan jarak horizontal untuk menyalip dan menyerang.
    
- Pengenalan fase serangan lawan.
    
- Respons cepat terhadap ancaman dan peluang counterattack.
    

Kamera tidak perlu mengikuti kendaraan secara vertikal. Pemain dapat dipertahankan di area bawah-tengah layar, sedangkan lintasan bergerak untuk menyimulasikan progress ke depan.

### 4.2. Art Style

Gaya visual menggunakan **2D top-down retro pixel art era arkade 1980-an**.

Karakteristik visual:

- Sprite kendaraan dilihat dari atas dengan siluet yang mudah dibedakan.
    
- Resolusi sprite relatif rendah dan pixel grid konsisten.
    
- Color palette terbatas yang menyampaikan suasana gurun pasca-apokaliptik.
    
- Kontras tinggi antara kendaraan, lintasan, efek serangan, dan elemen HUD.
    
- Efek visual sederhana seperti flashing merah untuk kerusakan dan asap biru untuk boost.
    
- Animasi kendaraan dibuat melalui pergantian sprite, bukan model 3D.
    

Palet warna dapat menggunakan warna pasir, cokelat karat, abu-abu logam, dan warna aksen untuk membedakan elemen gameplay. Warna merah digunakan untuk indikator kerusakan dan peringatan serangan, sedangkan biru digunakan untuk boost.

### 4.3. Prinsip Keterbacaan Visual

Prioritas visual adalah kendaraan pemain, posisi lawan, tanda serangan, batas lintasan, serta indikator gameplay yang relevan.

Scavenger Racer harus terlihat berbeda dari Spike Raider melalui bentuk bodi, aksesori, atau warna aksen. Gerigi ban pada Spike Raider harus mudah dikenali dari tampilan atas.

Fase wind-up perlu memiliki perubahan sprite yang jelas meskipun durasinya singkat. Efek serangan, flashing merah, dan asap boost tidak boleh menutupi informasi posisi kendaraan.

### 4.4. Arah Desain UI

UI menggunakan pixel font yang terbaca, panel sederhana, bingkai tegas, dan ikon berukuran konsisten.

Main Menu dan Game Over menggunakan panel overlay dengan latar gameplay yang dipause. HUD menggunakan elemen minimalis agar tidak mengurangi ruang pandang pada area balapan.

### 4.5. Resolusi Referensi dan Skala Asset

Game menggunakan **kanvas referensi portrait 360 × 640 piksel** untuk menentukan komposisi gameplay, ukuran sprite, dan tata letak UI. Resolusi ini dipilih agar ruang vertikal cukup untuk melihat lawan yang datang dari atas, posisi kendaraan pemain, HUD, dan progress lintasan tanpa membuat asset pixel art harus dibuat terlalu besar.

**Catatan rasio layar:** 360 × 640 memiliki rasio 9:16. Jika diperbesar tepat 3 kali, hasilnya adalah **1080 × 1920 (Full HD portrait)**, bukan 1920 × 1080 (Full HD landscape). Karena game menggunakan lintasan vertikal, versi awal sebaiknya mempertahankan area permainan portrait. Pada monitor 1920 × 1080, tampilkan viewport portrait di tengah layar dengan area samping berupa panel dekoratif, latar, atau letterboxing. Jangan meregangkan viewport 9:16 agar memenuhi layar 16:9 karena kendaraan dan UI akan terdistorsi. Jika nantinya game wajib memenuhi layar landscape, desain layout 16:9 perlu dirancang sebagai mode terpisah, bukan sekadar memperbesar kanvas portrait.

**Ukuran gameplay pada kanvas 360 × 640:**

| Elemen | Ukuran/posisi awal yang disarankan | Catatan |
|---|---|---|
| Kanvas gameplay | 360 × 640 px | Resolusi referensi; semua ukuran di tabel ini menggunakan satuan piksel kanvas. |
| Area jalan | Lebar sekitar 260–280 px, dipusatkan | Sisakan bahu jalan dan margin kiri/kanan; sesuaikan dengan sprite jalan yang tersedia. |
| Kendaraan pemain | Sekitar 32 × 48 px | Ukuran tampak pada kanvas, bukan keharusan resolusi file sumber. Sprite boleh memiliki resolusi sumber lebih tinggi lalu diskalakan. |
| Scavenger Racer | Sekitar 32 × 48 px | Jaga skala visual setara dengan kendaraan pemain. |
| Spike Raider | Sekitar 36 × 52 px, maksimal sekitar 40 × 56 px | Ukuran tambahan hanya untuk siluet dan gerigi yang perlu terbaca; jangan sampai memenuhi sebagian besar lebar jalan. |
| Hitbox kendaraan | Sekitar 75–85% dari siluet sprite | Gunakan hitbox lebih kecil daripada sprite agar interaksi terasa adil; sesuaikan setelah diuji. |
| Margin UI | 8–12 px dari tepi area portrait | Beri ruang aman untuk teks dan ikon. |
| HUD atas | Tinggi sekitar 36–48 px | Memuat posisi, progress, dan timer tanpa menutupi area kendaraan. |
| HUD bawah | Tinggi sekitar 64–88 px | Memuat speedometer, HP, boost, dan skor. |
| Area gameplay efektif | Kira-kira y = 48–552 px | Area antara HUD atas dan bawah; komposisi akhir disesuaikan saat prototipe. |
| Teks HUD utama | Sekitar 10–14 px | Gunakan pixel font yang terbaca pada skala referensi. |
| Ikon UI | Umumnya 16 × 16 atau 24 × 24 px | Gunakan ukuran lebih besar hanya untuk tombol utama atau indikator penting. |

Angka di atas adalah **ukuran awal untuk prototipe**, bukan batas mutlak. Prioritasnya adalah kendaraan pemain tetap mudah dikenali, beberapa kendaraan dapat terlihat bersamaan, dan ruang untuk membaca ancaman tetap tersedia. Jika sprite mobil yang sudah diimpor terlihat terlalu besar, ubah skala tampilannya di Unity atau ukuran Pixels Per Unit (PPU) secara konsisten; jangan langsung mengecilkan seluruh asset satu per satu tanpa standar.

**Standar asset pixel art:**

- Tentukan satu nilai PPU untuk semua sprite gameplay, misalnya **16 PPU atau 32 PPU**, lalu gunakan secara konsisten. Pilih berdasarkan ukuran piksel sumber dan hasil uji di Game View; jangan mencampur PPU tanpa alasan.
- Ukuran visual kendaraan ditentukan oleh dimensi yang tampak pada kanvas 360 × 640. Dimensi file sumber boleh lebih besar, tetapi skalanya harus menghasilkan ukuran tampak sesuai tabel.
- Gunakan filter **Point (no filter)** untuk sprite pixel art dan hindari kompresi lossy agar tepi piksel tetap tajam.
- Gunakan **Pixel Perfect Camera** jika paket/fitur yang sesuai tersedia pada proyek. Atur Reference Resolution ke 360 × 640 dan pastikan hasilnya tidak membuat sprite pecah atau bergeser saat resolusi berubah.
- Hindari penskalaan non-uniform pada sprite kendaraan. Skala X dan Y sebaiknya sama agar bentuk mobil tidak melebar atau memanjang.
- Untuk aset jalan berulang, buat ukuran segmen yang kompatibel dengan lebar jalan dan sambungan vertikal. Segmen boleh lebih tinggi dari layar, tetapi sambungan antarsegmen harus tidak terlihat.

**Pengaturan UI Unity:**

- Gunakan Canvas dengan **Canvas Scaler → UI Scale Mode: Scale With Screen Size**.
- Set **Reference Resolution: 360 × 640** dan **Screen Match Mode: Match Width Or Height**. Untuk viewport portrait, mulai pengujian dengan Match sekitar 0,5; sesuaikan jika elemen UI terlalu besar atau terlalu kecil.
- Pertahankan anchor UI pada tepi atau sudut yang relevan, bukan hanya posisi absolut, agar layout tetap stabil ketika ukuran jendela berubah.
- Pisahkan area permainan portrait dari area samping layar landscape. Area samping tidak boleh mengubah koordinat gameplay atau memengaruhi perhitungan progress.
- Uji minimal pada Game View 360 × 640, 720 × 1280, 1080 × 1920, dan pada jendela landscape 1920 × 1080 untuk memeriksa mode portrait di tengah layar.

## 5. Technical Scope & Engine Recommendation

### 5.1. Game Engine

**Unity 6** dipilih sebagai engine pengembangan karena sudah dikuasai dan memiliki ekosistem asset, dokumentasi, serta sumber belajar yang luas.

Fitur Unity yang relevan:

- Sistem 2D Sprite Renderer untuk kendaraan, lingkungan, efek, dan UI berbasis sprite.
    
- Input System untuk membaca input keyboard.
    
- Coroutine atau sistem timer untuk countdown, cooldown, dan durasi boost.
    
- Physics2D atau deteksi berbasis raycast untuk interaksi kendaraan dan AI.
    
- Canvas dan UI Toolkit atau Unity UI untuk HUD serta overlay menu.
    
- ScriptableObject untuk menyimpan konfigurasi kendaraan, lawan, dan parameter gameplay.
    

### 5.1.1. Pengaturan Resolusi dan Import Sprite di Unity 6

- Tetapkan 360 × 640 sebagai resolusi referensi portrait untuk komposisi gameplay dan UI.
- Untuk PC/Steam, jangan mengasumsikan semua monitor memiliki rasio portrait. Pada resolusi landscape, pertahankan viewport 9:16 di tengah layar dan gunakan area samping untuk dekorasi atau letterboxing.
- Periksa **Texture Import Settings** setiap sprite: Texture Type `Sprite (2D and UI)`, Sprite Mode sesuai kebutuhan, Filter Mode `Point (no filter)`, Compression `None` atau opsi lossless yang sesuai, dan Pixels Per Unit (PPU) yang konsisten.
- Jika sprite mobil tampak terlalu besar, periksa terlebih dahulu dimensi sprite, PPU, ukuran kamera, dan transform scale. Atur PPU atau scale berdasarkan standar bersama, bukan dengan memberi skala acak yang berbeda pada setiap prefab.
- Gunakan ukuran tampak kendaraan pemain sekitar 32 × 48 piksel pada kanvas referensi sebagai titik awal. Setelah itu, sesuaikan ukuran Scavenger Racer dan Spike Raider agar sebanding dan masih muat di jalan.
- Gunakan Pixel Perfect Camera bila sesuai dengan setup proyek. Jika tidak digunakan, tetap pastikan skala sprite dan posisi kamera tidak menghasilkan blur atau subpixel movement yang mengganggu pixel art.
- Canvas UI menggunakan Canvas Scaler dengan Reference Resolution 360 × 640. Semua posisi, ukuran, dan jarak UI di GDD dinyatakan dalam piksel kanvas referensi.

### 5.2. Batasan Cakupan Versi Awal

Versi awal difokuskan pada satu sirkuit, satu kendaraan pemain, dua jenis lawan, satu jenis serangan lawan, satu sistem dodge, satu jenis serangan pemain, sistem HP, boost, skor, timer, dan UI dasar.

Sistem modifikasi kendaraan berbasis Scrap, multiplayer, variasi senjata, serta boss dengan pola serangan khusus tidak termasuk cakupan awal.

### 5.3. Rekomendasi Implementasi

Sistem balapan perlu dipisahkan dari sistem visual scrolling. `RaceManager` menghitung jarak, timer, urutan finis, dan hasil balapan; `TrackScroller` hanya menampilkan gerakan lintasan berdasarkan kecepatan maju efektif. Gunakan dua atau tiga segmen jalan yang dapat diulang untuk membangun lintasan lurus tanpa sambungan yang terlihat.

`OpponentSpawner` sebaiknya membaca konfigurasi encounter yang diurutkan berdasarkan jarak spawn, bukan hanya timer. Simpan data lawan dalam `ScriptableObject` atau struktur konfigurasi setara, mencakup jenis prefab, jarak spawn, posisi horizontal, kecepatan, HP, reward skor, dan status penghalang progress.

AI lawan menggunakan state machine agar transisi wind-up, attack, dan recovery dapat dikontrol dengan jelas. Sistem input pemain perlu memisahkan pembacaan input, gerakan horizontal, serangan, dan dodge agar interaksi tidak saling mengganggu. Karena A/D saat ini dipakai untuk gerakan sekaligus double tap serangan, implementasi harus memiliki aturan prioritas input yang eksplisit; bila hasil pengujian membingungkan, pindahkan serangan ke tombol terpisah.

Aturan blockade Spike Raider harus diselaraskan pada tiga sistem: progress internal pemain, kecepatan maju efektif, dan scrolling lintasan. Ketiganya tidak boleh menunjukkan kondisi yang bertentangan. Setelah Spike Raider hancur, blockade dilepas dan sistem kembali ke kecepatan normal sesuai input pemain.

Seluruh parameter seperti kecepatan, HP, damage, durasi wind-up, cooldown, jarak spawn, jarak aman spawn, timer, dan boost sebaiknya dapat diubah tanpa harus mengedit logika utama script.

## 6. Daftar Kebutuhan Script

Daftar berikut merupakan rancangan pembagian tanggung jawab script. Nama file dapat disesuaikan dengan konvensi proyek.

|Script|Tanggung jawab|
|---|---|
|`GameManager.cs`|Mengatur state permainan, pause, countdown, gameplay, dan Game Over.|
|`RaceManager.cs`|Mengatur progress balapan, timer, urutan finis, dan hasil akhir.|
|`PlayerController.cs`|Mengatur input pemain, gerakan horizontal, gas, rem, dan batas lintasan.|
|`PlayerCombat.cs`|Mengatur input serangan, deteksi target, damage, dan cooldown serangan pemain.|
|`PlayerDodge.cs`|Mengatur input dodge, durasi perpindahan, serta pemeriksaan keberhasilan menghindar.|
|`VehicleHealth.cs`|Mengatur HP, damage, kondisi hancur, dan pemicu efek kerusakan.|
|`EnemyController.cs`|Mengatur gerakan horizontal, perilaku dasar, dan batas gerak lawan.|
|`EnemyAttackAI.cs`|Mengatur deteksi jarak dengan raycast, fase wind-up, attack, recovery, serta hasil serangan.|
|`EnemyProgressBlocker.cs`|Membatasi progress pemain ketika berhadapan dengan Spike Raider dan membuka jalur setelah lawan hancur.|
|`BoostSystem.cs`|Mengatur persediaan boost, aktivasi, durasi, batas kecepatan, dan efek visual.|
|`ScoreManager.cs`|Menghitung skor dari serangan dan penghancuran lawan.|
|`TrackScroller.cs`|Mengatur scrolling lintasan dan elemen lingkungan.|
|`OpponentSpawner.cs`|Mengatur spawn lawan, jenis kendaraan, dan posisi awal.|
|`RaceHUD.cs`|Memperbarui posisi, progress, timer, speedometer, HP, boost, dan skor.|
|`MainMenuUI.cs`|Mengatur tombol Play, Credits, dan perpindahan tampilan menu.|
|`GameOverUI.cs`|Menampilkan hasil permainan serta menangani tombol Restart dan Main Menu.|
|`StartCountdownUI.cs`|Mengatur aba-aba start dan tampilan fade in/out.|
|`DamageFeedback.cs`|Mengatur flashing merah ketika kendaraan menerima damage.|
|`AudioManager.cs`|Memutar musik, SFX gameplay, dan audio UI sesuai event permainan.|

### 6.1. Hubungan Antarsistem

`GameManager` menjadi pengatur state utama. `RaceManager` menentukan progress dan hasil balapan, sedangkan `PlayerController`, `PlayerCombat`, `PlayerDodge`, dan `BoostSystem` menangani aksi pemain.

`VehicleHealth` menjadi sumber data HP untuk pemain maupun lawan. Ketika HP mencapai nol, sistem ini mengirimkan event yang dapat digunakan oleh `RaceManager`, `ScoreManager`, `BoostSystem`, dan `EnemyProgressBlocker`.

`RaceHUD` menerima perubahan data dari sistem gameplay untuk memperbarui tampilan. UI tidak menghitung ulang aturan permainan secara mandiri. Konfigurasi encounter dapat disimpan dalam `ScriptableObject` seperti `RaceEncounterData`, yang memuat jarak spawn, prefab lawan, posisi horizontal, kecepatan maju, HP, reward skor, dan status blockade. `OpponentSpawner` membaca data tersebut dan membuat lawan sesuai progress balapan.

Untuk menghindari ketergantungan berlebihan, komunikasi antarsistem dapat menggunakan event C# atau event khusus yang disesuaikan dengan kebutuhan proyek.

## 7. Daftar Kebutuhan Asset

### 7.1. Sprite Kendaraan

- Sprite kendaraan pemain tampak atas dengan ukuran tampak target sekitar **32 × 48 px** pada kanvas referensi 360 × 640.
    
- Sprite Scavenger Racer dengan ukuran tampak target sekitar **32 × 48 px** agar sebanding dengan kendaraan pemain.
    
- Sprite Spike Raider dengan ukuran tampak target sekitar **36 × 52 px** (maksimal awal sekitar 40 × 56 px), termasuk gerigi ban yang harus tetap terbaca.
    
- Variasi sprite kendaraan untuk kondisi terkena damage atau hancur, dengan bounding box dan titik pivot yang konsisten antar-frame.
    
- Sprite fase wind-up dan attack untuk Spike Raider. Semua frame animasi harus memiliki ukuran kanvas yang konsisten agar sprite tidak terlihat meloncat saat berganti frame.
    
- Sprite atau variasi visual kendaraan ketika boost aktif. Efek tambahan tidak boleh memperbesar hitbox kendaraan.
    

Jika kendaraan menggunakan sistem HP 3 poin, indikator HP tidak harus divisualisasikan melalui tiga model kendaraan yang berbeda. Perubahan visual dapat ditangani melalui efek flashing dan UI.

### 7.2. Sprite Lingkungan dan Lintasan

- Tile atau sprite aspal/jalur balap gurun yang dirancang untuk viewport portrait 360 × 640; lebar jalan awal sekitar 260–280 px pada kanvas referensi.
    
- Bahu jalan dan batas lintasan yang menjaga kendaraan tetap berada dalam area bermain.
    
- Variasi tekstur gurun, pasir, dan bekas ban dengan detail yang tidak mengganggu keterbacaan kendaraan.
    
- Dekorasi lingkungan seperti bangkai kendaraan, rongsokan, batu, dan papan penanda.
    
- Elemen start dan finish.
    
- Sprite atau objek penanda batas lintasan.
    
- Elemen latar yang dapat di-scroll secara vertikal.
    

Aset lingkungan harus dapat diulang secara vertikal tanpa menghasilkan sambungan visual yang mencolok.

### 7.3. Sprite Efek Gameplay

- Efek flashing merah saat kendaraan menerima damage.
    
- Efek ledakan non-gore atau animasi kendaraan hancur.
    
- Asap biru dari knalpot saat boost aktif.
    
- Efek visual aktivasi boost.
    
- Efek visual serangan gerigi ban.
    
- Efek atau penanda singkat untuk memberikan umpan balik dodge berhasil.
    

Efek dodge dapat berupa perubahan posisi kendaraan dan efek garis gerak sederhana. Tidak diperlukan efek visual yang terlalu kompleks selama keberhasilan menghindar dapat dikenali melalui perilaku lawan.

### 7.4. Asset UI

- Logo Scrap Rush Arena.
    
- Tombol Play, Credits, Back, Restart, dan Main Menu.
    
- Panel Main Menu, Credits, dan Game Over.
    
- Pixel font untuk judul, informasi, dan skor.
    
- Ikon HP.
    
- Ikon boost bertema NOS/N₂O.
    
- Ikon Start, Finish, dan kendaraan pemain untuk indikator progress.
    
- Panel speedometer.
    
- Indikator posisi balapan.
    
- Indikator timer.
    
- Indikator skor.
    
- Teks dan elemen countdown.
    
- Indikator atau panel informasi ketika pemain menang atau kalah.
    
- Latar atau panel samping untuk mengisi ruang di luar viewport portrait ketika game dijalankan pada monitor landscape 16:9.
    

Pada kanvas referensi 360 × 640, gunakan margin UI sekitar 8–12 px, ikon umum 16 × 16 atau 24 × 24 px, HUD atas sekitar 36–48 px, dan HUD bawah sekitar 64–88 px sebagai titik awal. Teks HUD utama dapat dimulai pada ukuran 10–14 px. Ukuran akhir harus diuji di Game View agar tetap terbaca setelah diperbesar.

Seluruh elemen UI sebaiknya menggunakan resolusi dan pixel grid yang konsisten untuk menghindari tampilan buram. Gunakan Canvas Scaler dengan Reference Resolution 360 × 640, serta anchor yang sesuai agar layout tidak bergeser ketika ukuran jendela berubah.

### 7.5. Asset Pendukung Pengembangan

- Sprite placeholder untuk prototipe.
    
- Sprite sheet atau kumpulan sprite terorganisasi berdasarkan kategori.
    
- File konfigurasi palet warna.
    
- Referensi ukuran sprite dan pixel density.
    
- Font pixel yang sesuai dengan lisensi penggunaan.
    
- File audio dengan penamaan berdasarkan event gameplay.
    

## 8. Audio Direction

### 8.1. Musik Latar

Musik utama menggunakan pendekatan arcade racing dengan tempo cepat, ritme konsisten, dan energi tinggi. Nuansa musik dapat menggabungkan synthesizer retro, drum elektronik, dan elemen rock sederhana untuk mendukung tema balapan gurun pasca-apokaliptik.

Musik perlu menjaga intensitas sepanjang sesi singkat tanpa mengganggu keterbacaan efek suara penting.

Kata kunci pencarian:

- `retro arcade racing music`
    
- `80s synth racing game soundtrack`
    
- `fast paced chiptune action music`
    
- `post apocalyptic arcade game music`
    

### 8.2. Audio Kendaraan

Audio kendaraan harus memberikan umpan balik kecepatan dan aksi pemain.

Kebutuhan SFX:

- Mesin kendaraan saat idle.
    
- Mesin kendaraan saat berakselerasi.
    
- Mesin kendaraan pada kecepatan tinggi.
    
- Suara rem dan perlambatan.
    
- Suara mesin saat boost aktif.
    
- Suara pergerakan atau perpindahan kendaraan ke kiri dan kanan jika dibutuhkan.
    
- Suara kendaraan lawan yang memiliki karakteristik berbeda.
    

Kata kunci pencarian:

- `arcade car engine sound effect`
    
- `retro racing engine loop`
    
- `car acceleration sound effect`
    
- `arcade nitro boost sound effect`
    

### 8.3. Audio Pertarungan Kendaraan

Efek suara pertarungan harus memperjelas kapan serangan terjadi dan kapan pemain berhasil memanfaatkan peluang.

Kebutuhan SFX:

- Suara gerigi mekanis keluar dari ban.
    
- Suara serangan kendaraan.
    
- Suara benturan logam.
    
- Suara kendaraan terkena damage.
    
- Suara kendaraan hancur dengan pendekatan non-gore.
    
- Suara konfirmasi dodge berhasil.
    
- Suara serangan pemain mengenai lawan.
    
- Suara konfirmasi lawan hancur dan reward diperoleh.
    

Kata kunci pencarian:

- `mechanical spike deployment sound effect`
    
- `metal impact arcade game sound`
    
- `vehicle damage sound effect`
    
- `cartoon car crash sound effect`
    
- `arcade hit confirmation sound`
    
- `metal mechanism activation sound effect`
    

### 8.4. Audio Boost dan Reward

Boost perlu memiliki identitas audio yang berbeda dari suara mesin normal. Aktivasi boost dapat menggunakan suara mesin yang meningkat, dorongan energi singkat, dan efek suara berlapis selama durasi aktif.

Kebutuhan SFX:

- Aktivasi boost.
    
- Loop mesin saat boost aktif.
    
- Boost berakhir.
    
- Reward ketika kendaraan lawan hancur.
    
- Penambahan skor.
    

Kata kunci pencarian:

- `nitro activation sound effect`
    
- `arcade power up sound effect`
    
- `retro score increase sound effect`
    
- `game reward pickup sound effect`
    

### 8.5. Audio UI dan Countdown

UI menggunakan suara pendek dengan karakter retro agar konsisten dengan visual pixel art.

Kebutuhan SFX:

- Tombol UI ditekan.
    
- Tombol Play.
    
- Tombol Back.
    
- Countdown start.
    
- Sinyal GO!.
    
- Kemenangan.
    
- Kekalahan.
    
- Tombol Restart.
    

Kata kunci pencarian:

- `retro arcade UI click sound`
    
- `racing countdown sound effect`
    
- `race start signal sound effect`
    
- `8 bit victory sound effect`
    
- `arcade game over sound effect`
    

### 8.6. Prioritas Audio

Prioritas audio dari yang paling penting adalah:

1. Tanda serangan lawan dan dampak serangan.
    
2. Aktivasi boost dan penghancuran kendaraan.
    
3. Countdown dan sinyal start.
    
4. Feedback UI.
    
5. Musik latar dan ambience.
    

Efek serangan harus tetap terdengar jelas ketika musik sedang berada pada bagian yang intens. Audio perlu diatur dengan volume relatif agar informasi gameplay tidak tertutup oleh musik.

## 9. Rencana Implementasi

Pengembangan dilakukan bertahap agar kontrol, scrolling, progress, dan aturan blockade dapat diuji sebelum penambahan konten visual serta audio secara lengkap.

**Tahap 1 — Prototipe kontrol dan lintasan**

- Mengatur Game View dan viewport referensi portrait 360 × 640.
- Menetapkan PPU dan import settings yang konsisten untuk sprite pixel art.
- Menyesuaikan ukuran tampak mobil pemain ke sekitar 32 × 48 px dan menguji skala lawan.
- Membuat lintasan lurus dengan lebar awal sekitar 260–280 px dan dua atau tiga segmen jalan yang berulang.
- Mengimplementasikan gas, rem, inersia, gerakan horizontal, dan batas lintasan.
- Menambahkan speedometer sederhana dan Canvas Scaler UI dengan Reference Resolution 360 × 640.
- Memastikan scrolling jalan sesuai dengan kecepatan maju efektif.

**Tahap 2 — Sistem progress balapan**

- Membuat `RaceManager` dengan `finishDistance`, progress pemain, progress lawan, dan timer.
- Mengimplementasikan urutan posisi, garis finis, hasil menang/kalah, dan aturan ketika timer habis.
- Memastikan progress internal tidak bergantung pada posisi vertikal sprite.

**Tahap 3 — Spawn lawan dan pertarungan kendaraan**

- Membuat `OpponentSpawner` yang memunculkan lawan berdasarkan jarak balapan.
- Menambahkan Scavenger Racer dan Spike Raider.
- Mengimplementasikan serangan pemain, cooldown, AI wind-up/attack/recovery, dodge, HP, damage, dan kondisi kendaraan hancur.
- Menguji blockade Spike Raider dan memastikan progress, kecepatan maju efektif, serta scrolling tetap konsisten.
- Menambahkan skor dan reward boost.

**Tahap 4 — Boost dan UI**

- Mengimplementasikan aktivasi boost, durasi, batas kecepatan, dan efek visual.
- Membuat Main Menu, Credits, countdown, HUD, dan Game Over.
- Memastikan pause, restart, kembali ke menu, dan timer berfungsi dengan benar.

**Tahap 5 — Presentasi dan balancing**

- Mengganti placeholder dengan sprite final.
- Menambahkan efek visual dan audio.
- Menyetel jarak spawn encounter, jumlah lawan, kecepatan, durasi serangan, damage, timer, dan boost.
- Melakukan playtesting untuk memeriksa durasi sesi, kejelasan input, keterbacaan serangan, dan keadilan kondisi menang/kalah.

## 10. Masukan dan Hal yang Perlu Diperjelas

### 10.1. Konflik Input Arah dan Serangan

A dan D digunakan untuk mengatur posisi horizontal, dodge, dan serangan double tap. Penggunaan tiga fungsi pada tombol yang sama berisiko membuat input terasa tidak konsisten.

Solusi yang disarankan adalah memisahkan input berdasarkan pola dan timing secara eksplisit. Input satu kali atau menahan tombol digunakan untuk gerakan horizontal dan dodge, sedangkan double tap memicu serangan. Prioritas input harus ditetapkan agar double tap tidak mengakibatkan gerakan atau dodge yang tidak diinginkan.

Jika pengujian menunjukkan kontrol sulit dipahami, serangan sebaiknya dipindahkan ke tombol terpisah.

### 10.2. Definisi Posisi dan Progress Balapan

Progress balapan tidak dihitung hanya berdasarkan posisi vertikal sprite karena lintasan menggunakan scrolling vertikal dan kendaraan pemain relatif tetap di layar.

Aturan desain yang digunakan pada GDD ini adalah menyimpan progress internal terpisah untuk pemain dan setiap lawan. Posisi balapan dihitung dari nilai tersebut, sedangkan posisi horizontal hanya menentukan perpindahan jalur serta peluang menyalip. Lawan yang keluar dari layar tidak otomatis dianggap selesai; statusnya tetap ditentukan oleh `RaceManager`.

Implementasi perlu diuji untuk memastikan posisi HUD, urutan finis, dan timer konsisten dengan progress internal.

### 10.3. Aturan Menang dan Batas Waktu

Kondisi menang perlu konsisten antara mencapai finis lebih dahulu dan pemeriksaan posisi ketika timer habis.

Aturan yang disarankan:

- Jika pemain mencapai finis sebelum timer habis, pemain menang apabila menjadi pebalap pertama.
    
- Jika timer habis sebelum pemain mencapai finis, balapan dihentikan dan hasil ditentukan berdasarkan urutan progress.
    
- Jika pemain hancur, permainan langsung berakhir dengan status kalah.
    

Jika beberapa pebalap mencapai progress yang sama, gunakan aturan pembanding yang konsisten agar hasil tidak berubah secara acak.

### 10.4. Pembatasan Progress oleh Spike Raider

Spike Raider membatasi progress pemain berdasarkan nilai progress balapan, bukan hanya jarak antar-sprite. Selama blockade aktif, pemain masih dapat bergerak horizontal, menghindar, dan menyerang, tetapi tidak dapat melanjutkan progress melewati batas penghalang.

Aturan ini perlu disinkronkan dengan scrolling jalan dan kecepatan maju efektif. Setelah Spike Raider hancur, blockade dinonaktifkan dan progress kembali bertambah normal. Playtesting perlu memastikan blockade terasa sebagai tantangan gameplay, bukan sebagai bug gerakan atau tabrakan.

### 10.5. Keseimbangan HP dan Damage

HP maksimal 3 membuat setiap serangan memiliki dampak besar. Jika pemain menerima 1 damage per serangan, tiga serangan yang berhasil akan langsung mengakhiri permainan.

Durasi wind-up, jangkauan serangan, kecepatan lawan, dan kesempatan recovery perlu diseimbangkan agar pemain masih memiliki waktu untuk mengenali ancaman dan menghindar.

### 10.6. Definisi Reward Boost

Reward boost saat menghancurkan lawan dapat membuat pemain yang berhasil mengalahkan musuh memperoleh keuntungan beruntun. Hal ini sesuai dengan konsep risk-reward, tetapi berpotensi membuat pemain yang unggul semakin sulit dikejar.

Batas tiga unit boost sudah membantu membatasi penumpukan. Durasi boost dan peningkatan kecepatan perlu diuji agar tetap memberi keuntungan tanpa menghilangkan tantangan menyalip lawan.

### 10.7. Durasi Permainan dan Jumlah Lawan

Target tiga menit perlu diuji dengan jumlah lawan, panjang lintasan, kecepatan kendaraan, dan frekuensi Spike Raider yang sesuai.

Lima pebalap termasuk pemain merupakan titik awal, bukan angka final. Jika setiap Spike Raider menghalangi progress, terlalu banyak lawan tipe ini dapat membuat balapan lebih terasa seperti rangkaian duel daripada balapan arkade.

### 10.8. Kesesuaian Nama Mekanik dengan Implementasi

Mekanik parry pada konsep awal telah diganti menjadi dodge. Karena pemain tidak lagi menangkis atau membatalkan serangan, istilah dodge lebih akurat untuk implementasi saat ini.

Jika mekanik parry ingin dipertahankan sebagai identitas utama game pada pengembangan berikutnya, sistem perlu membedakan parry dari dodge melalui input, timing, dan hasil interaksi yang berbeda.

### 10.9. Scope Visual dan Audio

Prioritas aset sebaiknya diberikan kepada sprite kendaraan, perbedaan fase serangan, efek kerusakan, indikator HP, boost, dan HUD. Elemen tersebut berpengaruh langsung terhadap keterbacaan gameplay.

Variasi dekorasi lingkungan, animasi kompleks, dan detail visual tambahan dapat ditunda sampai kontrol, pertarungan, serta alur balapan sudah stabil.

### 10.10. Sumber Audio dan Lisensi

Audio yang ditemukan melalui pencarian internet perlu diperiksa lisensinya sebelum digunakan dalam game, terutama jika game akan didistribusikan melalui Steam. Simpan sumber, pembuat, jenis lisensi, dan ketentuan atribusi setiap aset yang digunakan.
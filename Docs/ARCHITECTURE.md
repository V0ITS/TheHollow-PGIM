# Arsitektur target

Dokumen ini mendefinisikan tanggung jawab sistem target. Runtime yang tersedia: `SetupInputProbe` (diagnostik Phase 1), `PlayerInputHandler`, `PlayerController`, dan `IsometricCameraFollow`. PlayerInput bawaan Unity mengelola perangkat/control scheme; handler membaca action dari instance yang sama. Manager lainnya belum diimplementasikan.

| Komponen | Tanggung jawab |
| --- | --- |
| GameManager | Status sesi: playing, paused, dead, ending; event perubahan status |
| SceneTransitionManager | Loading scene dan penentuan spawn/checkpoint tujuan |
| PlayerController | Input movement, rotasi, gravitasi, collision; tidak menghitung damage |
| PlayerCombat | Jadwal serangan, cooldown, hit detection; delegasi damage |
| PlayerStats | HP, level, EXP, statistik efektif; event perubahan dan kematian |
| PlayerInventory | Inventory milik pemain, pickup/use/equip; menghubungkan input dengan operasi inventory |
| EnemyController | AI state machine Idle/Patrol/Chase/Attack/Return/Death |
| EnemyStats | HP, attack, defense, reward EXP; data enemy dipisahkan dari AI |
| DamageSystem | Aturan perhitungan damage dan kontrak penerima hit; tanpa dependensi UI |
| ItemData | ScriptableObject immutable saat runtime: ID stabil, nama, kategori, icon, stack limit, efek/statistik |
| InventoryManager | Operasi slot, stack, kapasitas, tambah/hapus; bukan salinan inventory kedua atau singleton wajib |
| DoorController | Locked/Unlocked/Opened, syarat membuka, collider dan visual |
| PuzzleManager | Status puzzle dan event completion; tiap tipe puzzle punya logic terpisah |
| ObjectiveManager | Objective linear berdasarkan event; tidak mengendalikan AI/combat secara langsung |
| UIManager | Menampilkan data dan meneruskan permintaan UI; bukan pemilik HP/inventory |
| AudioManager | Musik dan SFX berdasarkan event gameplay |
| SaveManager | Serialisasi snapshot, load, versi format, penulisan ke persistentDataPath |

## Batas dan komunikasi

- Referensi komponen lokal lewat Inspector atau GetComponent; hindari global lookup setiap frame.
- Gunakan event C# untuk fakta seperti HealthChanged, EnemyDefeated, InventoryChanged, PuzzleCompleted. Subscriber subscribe/unsubscribe mengikuti lifecycle.
- Sistem yang meminta aksi langsung memakai API komponen, sedangkan UI/audio mendengar hasil. Event tidak wajib untuk setiap pemanggilan.
- ScriptableObject menyimpan definisi, bukan HP atau jumlah item runtime. Save memakai ID item/object yang stabil, bukan referensi scene.
- InventoryManager mengelola model slot; PlayerInventory memiliki instance model untuk Ethan. UI hanya membaca model dan memanggil operasi yang sama.
- Pisahkan komponen scene-local dari layanan persisten setelah transisi scene benar-benar diperlukan. Hindari singleton untuk semua manager.
- State yang akan disimpan: level, EXP, HP, inventory, equipment, stage/checkpoint, puzzle completion, boss completion. Restore harus mencegah reward boss/item quest berulang.

## Folder

`Assets/_Project/` mengikuti struktur konsep: Animations, Audio/Music, Audio/SFX, Materials, Models/{Characters,Enemies,Environment}, Prefabs/{Player,Enemies,Dungeon,Items,UI}, Scenes, Scripts/{Core,Player,Combat,Enemies,Inventory,Items,Dungeon,Puzzle,UI,SaveSystem}, ScriptableObjects, Settings, UI.

Tambahan `Editor/` untuk tool setup dan `Docs/` di root untuk dokumentasi. Asset pihak ketiga masuk `Assets/ThirdParty/`.

Penyesuaian master prompt: folder baru dibuat hanya ketika diperlukan. Folder kosong dari setup sebelumnya dipertahankan. Implementasi puzzle mendatang memakai `Scripts/Puzzles/`, objective memakai `Scripts/Objectives/`; `Scripts/Puzzle/` lama belum berisi kode. Nama sistem di tabel adalah rancangan, bukan instruksi membuat seluruh manager pada Phase 1.

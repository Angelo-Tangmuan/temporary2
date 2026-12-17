<?php
// Song Chart System - PHP CRUD version (single file, SQLite)
session_start();

// ---------------- DATABASE ----------------
$db = new PDO('sqlite:' . __DIR__ . '/songchart.db');
$db->setAttribute(PDO::ATTR_ERRMODE, PDO::ERRMODE_EXCEPTION);
$db->setAttribute(PDO::ATTR_DEFAULT_FETCH_MODE, PDO::FETCH_ASSOC);

$db->exec("
    CREATE TABLE IF NOT EXISTS songs (
        song_id INTEGER PRIMARY KEY AUTOINCREMENT,
        song_title TEXT NOT NULL,
        artist TEXT NOT NULL,
        genre TEXT NOT NULL,
        rating INTEGER NOT NULL,
        date_added TEXT NOT NULL
    )
");

// ---------------- HELPERS ----------------
function e($s) { return htmlspecialchars((string)$s, ENT_QUOTES, 'UTF-8'); }

function stars($n) {
    $n = max(1, min(5, (int)$n));
    return str_repeat('★', $n) . str_repeat('☆', 5 - $n);
}

function redirect($url = 'index.php') {
    header("Location: $url");
    exit;
}

function flash($msg, $type = 'ok') {
    $_SESSION['flash'] = ['msg' => $msg, 'type' => $type];
}

// ---------------- ACTIONS (Create / Update / Delete) ----------------
if ($_SERVER['REQUEST_METHOD'] === 'POST') {
    $action = $_POST['action'] ?? '';
    $title  = trim($_POST['song_title'] ?? '');
    $artist = trim($_POST['artist'] ?? '');
    $genre  = trim($_POST['genre'] ?? '');
    $rating = (int)($_POST['rating'] ?? 1);
    $id     = (int)($_POST['song_id'] ?? 0);

    if ($action === 'add') {
        if ($title === '' || $artist === '' || $genre === '' || $rating < 1 || $rating > 5) {
            flash('All fields are required.', 'err');
            redirect();
        }
        $stmt = $db->prepare(
            "INSERT INTO songs (song_title, artist, genre, rating, date_added) VALUES (?, ?, ?, ?, ?)"
        );
        $stmt->execute([$title, $artist, $genre, $rating, date('Y-m-d')]);
        flash('Song added.');
        redirect();
    }

    if ($action === 'update') {
        if ($id <= 0) {
            flash('Select a song first.', 'err');
            redirect();
        }
        if ($title === '' || $artist === '' || $genre === '' || $rating < 1 || $rating > 5) {
            flash('All fields are required.', 'err');
            redirect("index.php?edit=$id");
        }
        $stmt = $db->prepare(
            "UPDATE songs SET song_title = ?, artist = ?, genre = ?, rating = ? WHERE song_id = ?"
        );
        $stmt->execute([$title, $artist, $genre, $rating, $id]);
        flash('Song updated.');
        redirect();
    }

    if ($action === 'delete') {
        if ($id > 0) {
            $stmt = $db->prepare("DELETE FROM songs WHERE song_id = ?");
            $stmt->execute([$id]);
            flash('Song deleted.');
        }
        redirect();
    }

    redirect();
}

// ---------------- EDIT MODE (select a row) ----------------
$editing = null;
if (isset($_GET['edit'])) {
    $stmt = $db->prepare("SELECT * FROM songs WHERE song_id = ?");
    $stmt->execute([(int)$_GET['edit']]);
    $editing = $stmt->fetch() ?: null;
}

// ---------------- READ / SEARCH ----------------
// Basic search: by song title only
$q = trim($_GET['q'] ?? '');

if ($q !== '') {
    $stmt = $db->prepare(
        "SELECT * FROM songs WHERE song_title LIKE ? ORDER BY rating DESC, song_title ASC"
    );
    $stmt->execute(["%$q%"]);
} else {
    $stmt = $db->query("SELECT * FROM songs ORDER BY rating DESC, song_title ASC");
}
$songs = $stmt->fetchAll();

// Flash message
$flash = $_SESSION['flash'] ?? null;
unset($_SESSION['flash']);

// Form values
$f_title  = $editing['song_title'] ?? '';
$f_artist = $editing['artist'] ?? '';
$f_genre  = $editing['genre'] ?? '';
$f_rating = (int)($editing['rating'] ?? 1);
?>
<!DOCTYPE html>
<html lang="en">
<head>
<meta charset="UTF-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>Song Chart System</title>
<style>
    :root {
        --bg-main: #8CA9FF;
        --bg-header: #FFF2C6;
        --bg-section: #AAC4F5;
        --text-dark: #2c3e50;
    }
    * { box-sizing: border-box; }
    body {
        margin: 0;
        background: var(--bg-main);
        font-family: Arial, sans-serif;
        color: var(--text-dark);
        min-height: 100vh;
        display: flex;
        flex-direction: column;
    }
    header {
        background: var(--bg-header);
        text-align: center;
        padding: 28px 10px;
    }
    header h1 { margin: 0; font-size: 2rem; }
    main { flex: 1; padding: 20px; max-width: 1200px; width: 100%; margin: 0 auto; }

    .panel {
        background: var(--bg-section);
        padding: 18px;
        margin-bottom: 15px;
        border-radius: 4px;
    }
    .row { display: flex; gap: 20px; flex-wrap: wrap; margin-bottom: 10px; align-items: center; }
    .field { flex: 1; display: flex; align-items: center; gap: 8px; min-width: 260px; }
    .field label { font-weight: bold; font-size: 0.9rem; min-width: 80px; }
    input[type=text] {
        flex: 1; padding: 7px 8px; border: 1px solid #888; border-radius: 3px; font-size: 0.95rem;
    }

    .stars { font-size: 1.6rem; cursor: pointer; user-select: none; }
    .stars span { padding: 0 2px; }

    .buttons { display: flex; gap: 10px; flex-wrap: wrap; }
    .buttons form { flex: 1; display: contents; }
    .btn {
        flex: 1; min-width: 130px; padding: 10px; border: 0; border-radius: 3px;
        color: #fff; font-weight: bold; font-size: 0.95rem; cursor: pointer;
        text-align: center; text-decoration: none; display: inline-block;
    }
    .btn:disabled { opacity: 0.45; cursor: not-allowed; }
    .add    { background: #27ae60; }
    .update { background: #3498db; }
    .delete { background: #e74c3c; }
    .view   { background: #f39c12; }
    .search { background: #8e44ad; flex: 0 0 120px; min-width: 0; }

    table { width: 100%; border-collapse: collapse; background: #fff; }
    th, td { padding: 9px 10px; border-bottom: 1px solid #ddd; text-align: center; }
    th { background: #f0f0f0; }
    td.left, th.left { text-align: left; }
    tbody tr:hover { background: #eef3ff; cursor: pointer; }
    tr.selected { background: #cfe0ff !important; }
    .stars-cell { color: #e6a700; white-space: nowrap; }
    .table-wrap { overflow-x: auto; }

    .flash { padding: 10px 14px; margin-bottom: 15px; border-radius: 3px; font-weight: bold; }
    .flash.ok  { background: #d4edda; color: #155724; }
    .flash.err { background: #f8d7da; color: #721c24; }

</style>
</head>
<body>

<header>
    <h1>Song Chart System</h1>
</header>

<main>
    <?php if ($flash): ?>
        <div class="flash <?= e($flash['type']) ?>"><?= e($flash['msg']) ?></div>
    <?php endif; ?>

    <!-- INPUT FORM (Create / Update / Delete) -->
    <form method="post" action="index.php" id="songForm">
        <input type="hidden" name="song_id" value="<?= $editing ? (int)$editing['song_id'] : '' ?>">
        <input type="hidden" name="rating" id="ratingInput" value="<?= $f_rating ?>">

        <div class="panel">
            <div class="row">
                <div class="field">
                    <label for="song_title">Song Title:</label>
                    <input type="text" id="song_title" name="song_title" value="<?= e($f_title) ?>">
                </div>
                <div class="field">
                    <label for="artist">Artist:</label>
                    <input type="text" id="artist" name="artist" value="<?= e($f_artist) ?>">
                </div>
            </div>
            <div class="row">
                <div class="field">
                    <label for="genre">Genre:</label>
                    <input type="text" id="genre" name="genre" value="<?= e($f_genre) ?>">
                </div>
                <div class="field">
                    <label>Rating:</label>
                    <div class="stars" id="stars">
                        <?php for ($i = 1; $i <= 5; $i++): ?>
                            <span data-value="<?= $i ?>"><?= $i <= $f_rating ? '★' : '☆' ?></span>
                        <?php endfor; ?>
                    </div>
                </div>
            </div>
        </div>

        <div class="panel buttons">
            <button class="btn add" type="submit" name="action" value="add">Add Song</button>
            <button class="btn update" type="submit" name="action" value="update" <?= $editing ? '' : 'disabled' ?>>Update Song</button>
            <button class="btn delete" type="submit" name="action" value="delete" <?= $editing ? '' : 'disabled' ?>
                    onclick="return confirm('Delete this song?');">Delete Song</button>
            <a class="btn view" href="index.php">View All</a>
        </div>
    </form>

    <!-- SEARCH -->
    <form method="get" action="index.php" class="panel">
        <div class="row" style="margin:0">
            <div class="field">
                <label for="q">Search:</label>
                <input type="text" id="q" name="q" value="<?= e($q) ?>" placeholder="Search by song title">
            </div>
            <button class="btn search" type="submit">Search</button>
        </div>
    </form>

    <!-- SONG TABLE (Read) -->
    <div class="table-wrap">
        <table>
            <thead>
                <tr>
                    <th>Rank</th>
                    <th class="left">Title</th>
                    <th class="left">Artist</th>
                    <th>Genre</th>
                    <th>Rating</th>
                    <th>Date Added</th>
                </tr>
            </thead>
            <tbody>
            <?php if (!$songs): ?>
                <tr><td colspan="6">No songs to show.</td></tr>
            <?php else: ?>
                <?php foreach ($songs as $i => $s): ?>
                    <tr class="<?= ($editing && $editing['song_id'] == $s['song_id']) ? 'selected' : '' ?>"
                        onclick="window.location='index.php?edit=<?= (int)$s['song_id'] ?>'">
                        <td><?= $i + 1 ?></td>
                        <td class="left"><?= e($s['song_title']) ?></td>
                        <td class="left"><?= e($s['artist']) ?></td>
                        <td><?= e($s['genre']) ?></td>
                        <td class="stars-cell"><?= stars($s['rating']) ?></td>
                        <td><?= e($s['date_added']) ?></td>
                    </tr>
                <?php endforeach; ?>
            <?php endif; ?>
            </tbody>
        </table>
    </div>
</main>

<script>
    // Clickable star rating
    const starBox = document.getElementById('stars');
    const ratingInput = document.getElementById('ratingInput');

    function paintStars(value) {
        starBox.querySelectorAll('span').forEach(function (s) {
            s.textContent = Number(s.dataset.value) <= value ? '★' : '☆';
        });
    }

    starBox.addEventListener('click', function (e) {
        const span = e.target.closest('span');
        if (!span) return;
        const value = Number(span.dataset.value);
        ratingInput.value = value;
        paintStars(value);
    });
</script>

</body>
</html>

/**
 * NEON BREAKOUT
 * A modern take on the classic arcade game.
 */

const canvas = document.getElementById('gameCanvas');
const ctx = canvas.getContext('2d');

// Game State Enum
const GameState = {
    MENU: 'MENU',
    PLAYING: 'PLAYING',
    GAMEOVER: 'GAMEOVER'
};

// Configuration
const CONFIG = {
    paddleWidth: 120, // Base width (modified by difficulty)
    paddleHeight: 20,
    paddleSpeed: 8,
    ballSpeed: 15, // Base speed
    ballSize: 8,
    brickRows: 5,
    brickCols: 8,
    brickGap: 10,
    particleLife: 30
};

const DIFFICULTIES = {
    EASY: { ballSpeed: 10, paddleWidth: 140, rows: 4, name: 'EASY', hp: 1 },
    MEDIUM: { ballSpeed: 15, paddleWidth: 120, rows: 6, name: 'MEDIUM', hp: 1 },
    PRO: { ballSpeed: 18, paddleWidth: 100, rows: 8, name: 'PRO', hp: 2 },
    EXTREME: { ballSpeed: 22, paddleWidth: 80, rows: 10, name: 'EXTREME', hp: 2 },
    HARDCORE: { ballSpeed: 28, paddleWidth: 60, rows: 12, name: 'HARDCORE', hp: 3, sequence: true }
};

const ITEM_TYPES = {
    PADDLE_EXPAND: { color: '#00ff00', label: 'WIDEN' },
    PADDLE_SHRINK: { color: '#ff0000', label: 'SHRINK' },
    BALL_SLOW: { color: '#0000ff', label: 'SLOW' },
    BALL_FAST: { color: '#ff8800', label: 'FAST' },
    DEATH: { color: '#666666', label: 'DEATH' } // Just for fun/hardcore
};

// Game Variables
let state = GameState.MENU;
let currentDifficulty = 'MEDIUM';
let score = 0;
let lastTime = 0;
let activeBuffs = []; // To track temporary effects if we add timers later
let highScores = [];
const STORAGE_KEY = 'neon-breakout-highscores';

// Entities
const paddle = {
    x: 0,
    y: 0,
    width: CONFIG.paddleWidth,
    height: CONFIG.paddleHeight,
    color: '#00f3ff',
    dx: 0
};

const ball = {
    x: 0,
    y: 0,
    dx: 0,
    dy: 0,
    radius: CONFIG.ballSize,
    color: '#ffffff',
    active: false
};

let bricks = [];
let particles = [];
let items = [];
let targetBrickIndex = 0; // For sequence mode

// Input Handling
const keys = {
    ArrowLeft: false,
    ArrowRight: false
};

// --- INITIALIZATION ---

function resize() {
    canvas.width = window.innerWidth;
    canvas.height = window.innerHeight;
    resetGame();
}

function resetGame() {
    const diff = DIFFICULTIES[currentDifficulty];

    // Reset Paddle
    paddle.width = diff.paddleWidth;
    paddle.x = canvas.width / 2 - paddle.width / 2;
    paddle.y = canvas.height - 60;

    // Reset Ball
    ball.x = canvas.width / 2;
    ball.y = paddle.y - 20;
    ball.dx = 0;
    ball.dy = 0;
    ball.active = false;
    // Store base speed for resets
    ball.baseSpeed = diff.ballSpeed;

    // Create Bricks
    createBricks(diff.rows);

    // Reset Particles & Items
    particles = [];
    items = [];
}

function createBricks(rows) {
    bricks = [];
    const diff = DIFFICULTIES[currentDifficulty];
    const brickWidth = (canvas.width - (CONFIG.brickGap * (CONFIG.brickCols + 1))) / CONFIG.brickCols;
    const brickHeight = 25; // Slightly smaller to fit more rows
    const startY = 60;

    const colors = ['#ff00ff', '#ff00aa', '#aa00ff', '#5500ff', '#0000ff', '#0099ff'];

    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < CONFIG.brickCols; c++) {
            let isWhite = Math.random() < 0.2;
            let color = isWhite ? '#ffffff' : colors[r % colors.length];

            bricks.push({
                x: CONFIG.brickGap + c * (brickWidth + CONFIG.brickGap),
                y: startY + r * (brickHeight + CONFIG.brickGap),
                width: brickWidth,
                height: brickHeight,
                color: color,
                baseColor: color,
                type: isWhite ? 'special' : 'normal',
                active: true,
                hp: diff.hp,
                maxHp: diff.hp
            });
        }
    }

    // Reset sequence target
    targetBrickIndex = 0;
    if (diff.sequence) {
        // Initial setup for sequence: only first brick is colored, others are gray
        updateBrickVisuals();
    }
}

function updateBrickVisuals() {
    const diff = DIFFICULTIES[currentDifficulty];
    if (!diff.sequence) return;

    bricks.forEach((b, index) => {
        if (index === targetBrickIndex) {
            b.color = b.baseColor;
        } else {
            b.color = '#333333'; // Desaturated/Dark
        }
    });
}

// --- INPUT LISTENERS ---

window.addEventListener('resize', resize);
// Difficulty Selection
document.querySelectorAll('.diff-btn').forEach(btn => {
    btn.addEventListener('click', (e) => {
        // Remove active class from all
        document.querySelectorAll('.diff-btn').forEach(b => b.classList.remove('selected'));
        // Add to clicked
        e.target.classList.add('selected');
        // Set difficulty
        currentDifficulty = e.target.dataset.diff;
    });
});

window.addEventListener('keydown', (e) => {
    if (e.code in keys) keys[e.code] = true;

    // Start game on Space or Click if in MENU
    if (state === GameState.MENU && (e.code === 'Space' || e.code === 'Enter')) {
        startGame();
    }
});

window.addEventListener('keyup', (e) => {
    if (e.code in keys) keys[e.code] = false;
});

window.addEventListener('mousemove', (e) => {
    if (state === GameState.PLAYING) {
        // Simple mouse control for paddle
        paddle.x = e.clientX - paddle.width / 2;
    }
});

document.addEventListener('click', (e) => {
    // Prevent starting if clicking a difficulty button
    if (e.target.classList.contains('diff-btn')) return;

    if (state === GameState.MENU || state === GameState.GAMEOVER) {
        //startGame(); // Removing click to start to avoid accidental starts when clicking buttons
        // Only start if clicking title or background, not buttons
        // Actually, let's strictly require SPACE or a specific "START" button, or just click anywhere usually works
        // But now we have buttons in the menu.
        // Let's just rely on Space/Enter for now as per the text added "Press SPACE to Start"
    } else if (state === GameState.PLAYING && !ball.active) {
        launchBall();
    }
});

function startGame() {
    state = GameState.PLAYING;
    score = 0;
    updateScoreUI();
    document.getElementById('start-screen').classList.remove('active');
    document.getElementById('game-over-screen').classList.remove('active');
    resetGame();
}

function launchBall() {
    ball.active = true;
    ball.dx = (Math.random() - 0.5) * CONFIG.ballSpeed * 2;
    ball.dy = -CONFIG.ballSpeed;
}

// --- IMPOSSIBLE MODE LOGIC ---
let isHackedMode = false;
let secretClicks = 0;
let difficultyMultiplier = 1.0;

// Setup Secret Trigger on Title
const titleElement = document.querySelector('#start-screen h1');
titleElement.style.userSelect = 'none'; // Make it clickable without selecting text
titleElement.addEventListener('click', (e) => {
    e.stopPropagation(); // Don't start game on title click
    secretClicks++;
    console.log("System security level: " + (3 - secretClicks));

    if (secretClicks === 3) {
        isHackedMode = true;
        titleElement.style.color = '#ff0000';
        titleElement.style.textShadow = '0 0 10px #ff0000, 0 0 20px #ff0000';
        titleElement.innerText = "HACKED MODE";
        // Visual feedback sound or effect could go here

        // Reset secret after visual cue mostly
        setTimeout(() => {
            titleElement.style.color = ''; // Reset to css default
            titleElement.innerText = "NEON BREAKOUT";
        }, 2000);
    }
});


// --- BOUCLE DE JEU (GAME LOOP) ---
// C'est ici que la magie opère 60 fois par seconde !

function update(dt) {
    if (state !== GameState.PLAYING) return;

    // 1. Mouvement de la raquette
    if (keys.ArrowLeft) paddle.x -= CONFIG.paddleSpeed;
    if (keys.ArrowRight) paddle.x += CONFIG.paddleSpeed;

    // Empêcher la raquette de sortir de l'écran
    if (paddle.x < 0) paddle.x = 0;
    if (paddle.x + paddle.width > canvas.width) paddle.x = canvas.width - paddle.width;

    // 2. La balle suit la raquette avant le lancement
    if (!ball.active) {
        ball.x = paddle.x + paddle.width / 2;
        ball.y = paddle.y - ball.radius - 2;
    } else {
        // 3. Physique de la balle
        ball.x += ball.dx;
        ball.y += ball.dy;

        // Rebond sur les murs (Gauche/Droite)
        if (ball.x - ball.radius < 0 || ball.x + ball.radius > canvas.width) {
            ball.dx *= -1;
        }
        // Rebond sur le plafond
        if (ball.y - ball.radius < 0) {
            ball.dy *= -1;
        }

        // 4. Collision Balle / Raquette
        if (ball.dy > 0 && // La balle doit descendre
            ball.y + ball.radius > paddle.y &&
            ball.y - ball.radius < paddle.y + paddle.height &&
            ball.x > paddle.x &&
            ball.x < paddle.x + paddle.width) {

            ball.dy *= -1; // Hop, ça remonte !

            // Effet : Donner de l'angle selon l'endroit de l'impact
            const hitPoint = ball.x - (paddle.x + paddle.width / 2);
            ball.dx = hitPoint * 0.15;

            // --- AUGMENTATION DE LA DIFFICULTÉ (Mode Impossible) ---
            // La balle accélère de 5% à chaque coup
            ball.dx *= 1.05;
            ball.dy *= 1.05;

            // La raquette rétrécit ! (Stress maximum)
            if (paddle.width > 40) {
                paddle.width *= 0.98;
            }
        }

        // 5. Game Over (La balle tombe en bas)
        if (ball.y - ball.radius > canvas.height) {
            state = GameState.GAMEOVER;
            document.getElementById('game-over-screen').classList.add('active');

            checkHighScore();

            // On réinitialise la difficulté pour la prochaine partie
            difficultyMultiplier = 1.0;
            paddle.width = CONFIG.paddleWidth;
        }

        // 6. Collision avec les Briques
        const diff = DIFFICULTIES[currentDifficulty];
        let activeBricksCount = 0;
        let allCleared = true;

        for (let i = 0; i < bricks.length; i++) {
            let b = bricks[i];
            if (b.active) {
                activeBricksCount++;
                allCleared = false;

                if (
                    ball.x > b.x &&
                    ball.x < b.x + b.width &&
                    ball.y > b.y &&
                    ball.y < b.y + b.height
                ) {
                    // --- HARDCORE LOGIC: Sequence & Insta-Death ---
                    if (diff.sequence) {
                        if (i !== targetBrickIndex) {
                            // Hit the WRONG brick in sequence!
                            state = GameState.GAMEOVER;
                            document.getElementById('game-over-screen').classList.add('active');
                            checkHighScore();
                            return; // Game stopped
                        }
                    }

                    ball.dy *= -1; // Rebond

                    // Reduce HP
                    b.hp--;

                    // Visual feedback for hit
                    spawnParticles(ball.x, ball.y, b.color);

                    if (b.hp <= 0) {
                        b.active = false;
                        score += 100 * (diff.hp || 1);

                        // Spawn Item?
                        if (b.type === 'special' || Math.random() < 0.05) {
                            spawnItem(b.x + b.width / 2, b.y + b.height / 2);
                        }

                        // Update Sequence Target
                        if (diff.sequence) {
                            targetBrickIndex++;
                            updateBrickVisuals();
                        }
                    } else {
                        // Brick survived hit: flash to show damage
                        const originalColor = b.color;
                        b.color = '#ffffff'; // Flash white
                        setTimeout(() => {
                            if (b.active) b.color = originalColor;
                        }, 50);
                    }

                    updateScoreUI();
                }
            }
        }

        // 7. Update Items
        for (let i = items.length - 1; i >= 0; i--) {
            let item = items[i];
            item.y += item.dy;

            // Collision with Paddle
            if (
                item.y + 10 > paddle.y &&
                item.y - 10 < paddle.y + paddle.height &&
                item.x > paddle.x &&
                item.x < paddle.x + paddle.width
            ) {
                applyItemEffect(item.type);
                items.splice(i, 1);
                continue;
            }

            // Remove if off screen
            if (item.y > canvas.height) {
                items.splice(i, 1);
            }
        }

        // --- MÉCANIQUE IMPOSSIBLE (TROLL) ---
        // Si le mode "Hacked" n'est pas activé, les briques reviennent à la vie !
        if (!isHackedMode && activeBricksCount < 5) {
            let respawned = 0;
            for (let b of bricks) {
                if (!b.active && Math.random() > 0.5) {
                    b.active = true;
                    spawnParticles(b.x + b.width / 2, b.y + b.height / 2, '#ffffff'); // Effet blanc de réapparition
                    respawned++;
                }
                if (respawned > 5) break;
            }
        }

        // VICTOIRE (Seulement si Hacked Mode est activé)
        if (allCleared && isHackedMode) {
            alert("SYSTÈME PIRATÉ. VICTOIRE CONFIRMÉE.");
            resetGame();
        }
    }

    // Gestion des particules (explosions)
    for (let i = particles.length - 1; i >= 0; i--) {
        const p = particles[i];
        p.x += p.dx;
        p.y += p.dy;
        p.life--; // Durée de vie
        p.alpha = p.life / CONFIG.particleLife; // Disparition progressive
        if (p.life <= 0) particles.splice(i, 1);
    }
}

function spawnItem(x, y) {
    const keys = Object.keys(ITEM_TYPES);
    const typeKey = keys[Math.floor(Math.random() * keys.length)];
    const type = ITEM_TYPES[typeKey];

    items.push({
        x: x,
        y: y,
        dy: 3, // Fall speed
        type: typeKey,
        color: type.color,
        label: type.label
    });
}

function applyItemEffect(type) {
    // Reset temporary buffs if we want simple toggle logic, or stack them?
    // For simplicity, let's just apply changes directly to Current state

    switch (type) {
        case 'PADDLE_EXPAND':
            paddle.width = Math.min(paddle.width * 1.5, canvas.width);
            break;
        case 'PADDLE_SHRINK':
            paddle.width = Math.max(paddle.width * 0.7, 40);
            break;
        case 'BALL_SLOW':
            // Don't reduce active velocity instantly if negative direction, multiply magnitude
            let speed = Math.sqrt(ball.dx * ball.dx + ball.dy * ball.dy);
            if (speed > 5) { // Min speed cap
                ball.dx *= 0.8;
                ball.dy *= 0.8;
            }
            break;
        case 'BALL_FAST':
            ball.dx *= 1.2;
            ball.dy *= 1.2;
            break;
        case 'DEATH':
            // Nasty surprise
            paddle.width = 10;
            break;
    }
}

function spawnParticles(x, y, color) {
    for (let i = 0; i < 10; i++) {
        particles.push({
            x: x,
            y: y,
            dx: (Math.random() - 0.5) * 5,
            dy: (Math.random() - 0.5) * 5,
            life: CONFIG.particleLife,
            color: color,
            alpha: 1
        });
    }
}

function draw() {
    // Clear Canvas with a slight fade trail effect (optional, strictly clear for now)
    ctx.fillStyle = CONFIG.bg_color || '#050505';
    ctx.fillRect(0, 0, canvas.width, canvas.height);

    // Draw Paddle
    ctx.shadowBlur = 20;
    ctx.shadowColor = paddle.color;
    ctx.fillStyle = paddle.color;
    ctx.fillRect(paddle.x, paddle.y, paddle.width, paddle.height);

    // Draw Ball
    ctx.shadowBlur = 15;
    ctx.shadowColor = ball.color;
    ctx.beginPath();
    ctx.arc(ball.x, ball.y, ball.radius, 0, Math.PI * 2);
    ctx.fillStyle = ball.color;
    ctx.fill();

    // Draw Bricks
    for (let b of bricks) {
        if (b.active) {
            ctx.shadowBlur = 10;
            ctx.shadowColor = b.color;
            ctx.fillStyle = b.color;
            ctx.fillRect(b.x, b.y, b.width, b.height);
        }
    }

    // Draw Particles
    for (let p of particles) {
        ctx.shadowBlur = 5;
        ctx.shadowColor = p.color;
        ctx.fillStyle = p.color;
        ctx.globalAlpha = p.alpha;
        ctx.fillRect(p.x, p.y, 4, 4);
    }
    ctx.globalAlpha = 1; // Reset alpha

    // Draw Items
    for (let item of items) {
        ctx.shadowBlur = 10;
        ctx.shadowColor = item.color;
        ctx.fillStyle = item.color;

        // Draw capsule shape
        ctx.beginPath();
        // roundRect might not be supported in all older browsers, but modern one yes.
        // Fallback to rect if needed, but we used it before? No this is new.
        if (ctx.roundRect) {
            ctx.roundRect(item.x - 15, item.y - 10, 30, 20, 5);
        } else {
            ctx.fillRect(item.x - 15, item.y - 10, 30, 20);
        }
        ctx.fill();

        // Draw Text
        ctx.fillStyle = '#000'; // Contrast text
        ctx.font = '10px Arial';
        ctx.textAlign = 'center';
        ctx.textBaseline = 'middle';
        ctx.fillText(item.label, item.x, item.y);
    }

    ctx.shadowBlur = 0; // Reset
}

function loop(timestamp) {
    const dt = timestamp - lastTime;
    lastTime = timestamp;

    update(dt);
    draw();

    requestAnimationFrame(loop);
}

function updateScoreUI() {
    document.getElementById('score-value').textContent = score.toString().padStart(4, '0');
}

// --- LEADERBOARD LOGIC ---

function loadHighScores() {
    const saved = localStorage.getItem(STORAGE_KEY);
    highScores = saved ? JSON.parse(saved) : [
        { name: 'BOT', score: 5000 },
        { name: 'KID', score: 3000 },
        { name: 'NEW', score: 1000 }
    ];
    updateLeaderboardUI();
}

function updateLeaderboardUI() {
    const list = document.getElementById('leaderboard-list');
    list.innerHTML = '';
    highScores.sort((a, b) => b.score - a.score).slice(0, 5).forEach(entry => {
        const div = document.createElement('div');
        div.className = 'score-entry';
        div.innerHTML = `<span>${entry.name}</span><span>${entry.score}</span>`;
        list.appendChild(div);
    });
}

function checkHighScore() {
    const isHigh = highScores.length < 5 || score > highScores[highScores.length - 1].score;
    const form = document.getElementById('name-form');
    const restartMsg = document.getElementById('restart-msg');

    if (isHigh) {
        form.style.display = 'block';
        restartMsg.style.display = 'none';
        document.getElementById('player-name').focus();
    } else {
        form.style.display = 'none';
        restartMsg.style.display = 'block';
    }
}

document.getElementById('save-btn').addEventListener('click', saveScore);
document.getElementById('player-name').addEventListener('keypress', (e) => {
    if (e.key === 'Enter') saveScore();
});

function saveScore() {
    const nameInput = document.getElementById('player-name');
    const name = nameInput.value.toUpperCase() || 'AAA';

    highScores.push({ name, score });
    highScores.sort((a, b) => b.score - a.score);
    highScores = highScores.slice(0, 5);

    localStorage.setItem(STORAGE_KEY, JSON.stringify(highScores));

    document.getElementById('name-form').style.display = 'none';
    document.getElementById('restart-msg').style.display = 'block';
    updateLeaderboardUI();
}

// Start
loadHighScores();
resize(); // Set initial size
requestAnimationFrame(loop);

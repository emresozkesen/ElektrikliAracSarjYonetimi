// YİM Enerji Yönetimi & Şarj Ağı İnteraktif Yardımcıları

document.addEventListener("DOMContentLoaded", () => {
    initYimHeroScene();
    initTariffCalculator();
    initStationFilters();
    initCouponCopy();
});

function initYimHeroScene() {
    const canvas = document.getElementById("yimHeroBgCanvas");
    if (!canvas) return;
    const ctx = canvas.getContext("2d");
    if (!ctx) return;

    let width = 0;
    let height = 0;
    let dpr = Math.min(window.devicePixelRatio || 1, 2);

    const resize = () => {
        const rect = canvas.getBoundingClientRect();
        width = Math.max(320, rect.width);
        height = Math.max(320, rect.height);
        dpr = Math.min(window.devicePixelRatio || 1, 2);
        canvas.width = Math.round(width * dpr);
        canvas.height = Math.round(height * dpr);
        ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
    };

    resize();
    window.addEventListener("resize", resize);

    const easeInOutCubic = (t) => t < 0.5 ? 4 * t * t * t : 1 - Math.pow(-2 * t + 2, 3) / 2;

    const particles = Array.from({ length: 28 }, (_, i) => ({
        x: (i * 0.037) % 1,
        y: 0.12 + ((i * 0.19) % 0.55),
        r: 1.2 + (i % 3) * 0.7,
        speed: 0.015 + (i % 4) * 0.006,
        alpha: 0.2 + (i % 5) * 0.1
    }));

    const loopMs = 12000;
    const startTime = performance.now();

    const drawWindTurbine = (tx, ty, scale, angle) => {
        ctx.save();
        ctx.translate(tx, ty);
        ctx.strokeStyle = "rgba(148, 163, 184, 0.22)";
        ctx.lineWidth = 2 * scale;
        ctx.beginPath();
        ctx.moveTo(0, 0);
        ctx.lineTo(0, -68 * scale);
        ctx.stroke();

        ctx.translate(0, -68 * scale);
        ctx.rotate(angle);
        ctx.fillStyle = "rgba(56, 189, 248, 0.25)";
        for (let b = 0; b < 3; b++) {
            ctx.rotate((Math.PI * 2) / 3);
            ctx.beginPath();
            ctx.moveTo(0, 0);
            ctx.lineTo(3 * scale, -34 * scale);
            ctx.lineTo(-2 * scale, -34 * scale);
            ctx.closePath();
            ctx.fill();
        }
        ctx.restore();
    };

    const drawYimStation = (sx, roadY, chargingRatio) => {
        ctx.save();

        // İstasyon zemini hafif ışık yansıması
        const glow = ctx.createRadialGradient(sx, roadY, 10, sx, roadY - 25, 190);
        glow.addColorStop(0, chargingRatio > 0 ? "rgba(46, 229, 157, 0.28)" : "rgba(0, 168, 232, 0.20)");
        glow.addColorStop(1, "rgba(0, 0, 0, 0)");
        ctx.fillStyle = glow;
        ctx.fillRect(sx - 200, roadY - 200, 400, 220);

        // Sol ve sağ kanopi kolonları
        ctx.fillStyle = "#0e2b4b";
        ctx.fillRect(sx - 92, roadY - 135, 10, 135);
        ctx.fillRect(sx + 82, roadY - 135, 10, 135);

        // Kanopi çatısı
        ctx.fillStyle = "#08203a";
        ctx.beginPath();
        ctx.roundRect(sx - 120, roadY - 166, 240, 34, 8);
        ctx.fill();

        // Kanopi alt LED şeridi (mavi-yeşil geçiş)
        const ledGrad = ctx.createLinearGradient(sx - 115, 0, sx + 115, 0);
        ledGrad.addColorStop(0, "#0072ce");
        ledGrad.addColorStop(0.5, "#00a8e8");
        ledGrad.addColorStop(1, "#2ee59d");
        ctx.fillStyle = ledGrad;
        ctx.fillRect(sx - 112, roadY - 135, 224, 4);

        // Işıklı YİM Tabelası
        ctx.fillStyle = "rgba(6, 24, 44, 0.92)";
        ctx.strokeStyle = "rgba(46, 229, 157, 0.65)";
        ctx.lineWidth = 1.6;
        ctx.beginPath();
        ctx.roundRect(sx - 56, roadY - 184, 112, 34, 9);
        ctx.fill();
        ctx.stroke();

        // Şimşek ikonu + YİM yazısı
        ctx.fillStyle = "#2ee59d";
        ctx.beginPath();
        ctx.moveTo(sx - 31, roadY - 176);
        ctx.lineTo(sx - 39, roadY - 165);
        ctx.lineTo(sx - 33, roadY - 165);
        ctx.lineTo(sx - 35, roadY - 157);
        ctx.lineTo(sx - 26, roadY - 168);
        ctx.lineTo(sx - 32, roadY - 168);
        ctx.closePath();
        ctx.fill();

        ctx.fillStyle = "#ffffff";
        ctx.font = "800 18px 'Plus Jakarta Sans', 'Segoe UI', sans-serif";
        ctx.textAlign = "left";
        ctx.textBaseline = "middle";
        ctx.fillText("YİM", sx - 18, roadY - 166);

        ctx.fillStyle = "#38bdf8";
        ctx.font = "700 9px 'Plus Jakarta Sans', 'Segoe UI', sans-serif";
        ctx.fillText("300 kW", sx + 18, roadY - 166);

        // Sağ taraftaki DC Şarj Ünitesi Kulesi
        const towerX = sx + 48;
        ctx.fillStyle = "#102f52";
        ctx.strokeStyle = "rgba(56, 189, 248, 0.55)";
        ctx.lineWidth = 1.4;
        ctx.beginPath();
        ctx.roundRect(towerX, roadY - 82, 28, 82, 6);
        ctx.fill();
        ctx.stroke();

        // Kule ekranı ve şarj dolum çubuğu
        ctx.fillStyle = "#06182c";
        ctx.fillRect(towerX + 5, roadY - 72, 18, 26);

        const barLevel = chargingRatio > 0 ? chargingRatio : 0.35;
        ctx.fillStyle = "#2ee59d";
        ctx.fillRect(towerX + 8, roadY - 49 - (barLevel * 18), 12, barLevel * 18);

        ctx.restore();
        return { portX: towerX + 4, portY: roadY - 52 };
    };

    const drawEvCar = (cx, roadY, wheelRot, headlightAlpha, chargingRatio) => {
        ctx.save();
        ctx.translate(cx, roadY);

        // Araç altı gölge
        ctx.fillStyle = "rgba(0, 0, 0, 0.45)";
        ctx.beginPath();
        ctx.ellipse(0, 0, 62, 6, 0, 0, Math.PI * 2);
        ctx.fill();

        // Far ışık konisi
        if (headlightAlpha > 0.05) {
            const beam = ctx.createLinearGradient(56, -20, 210, -8);
            beam.addColorStop(0, `rgba(186, 230, 253, ${headlightAlpha * 0.42})`);
            beam.addColorStop(1, "rgba(186, 230, 253, 0)");
            ctx.fillStyle = beam;
            ctx.beginPath();
            ctx.moveTo(54, -22);
            ctx.lineTo(205, -40);
            ctx.lineTo(205, 0);
            ctx.lineTo(54, -14);
            ctx.closePath();
            ctx.fill();
        }

        // Gövde
        const bodyGrad = ctx.createLinearGradient(-58, -42, 58, -8);
        bodyGrad.addColorStop(0, "#0f3460");
        bodyGrad.addColorStop(0.55, "#19538a");
        bodyGrad.addColorStop(1, "#00a8e8");
        ctx.fillStyle = bodyGrad;
        ctx.beginPath();
        ctx.moveTo(-54, -10);
        ctx.lineTo(-56, -24);
        ctx.quadraticCurveTo(-48, -32, -26, -34);
        ctx.lineTo(-8, -46);
        ctx.quadraticCurveTo(16, -47, 34, -33);
        ctx.quadraticCurveTo(56, -30, 58, -16);
        ctx.lineTo(55, -9);
        ctx.closePath();
        ctx.fill();

        // Cam tavan / pencere
        ctx.fillStyle = "rgba(6, 24, 44, 0.85)";
        ctx.beginPath();
        ctx.moveTo(-22, -32);
        ctx.lineTo(-6, -43);
        ctx.quadraticCurveTo(14, -44, 29, -32);
        ctx.closePath();
        ctx.fill();

        // Yan neon enerji çizgisi
        ctx.strokeStyle = chargingRatio > 0 ? "#2ee59d" : "#38bdf8";
        ctx.lineWidth = 2;
        ctx.beginPath();
        ctx.moveTo(-42, -19);
        ctx.lineTo(44, -18);
        ctx.stroke();

        // Ön ve arka LED far
        ctx.fillStyle = "#e0f2fe";
        ctx.fillRect(51, -22, 6, 4);
        ctx.fillStyle = "#fb7185";
        ctx.fillRect(-56, -22, 5, 4);

        // Şarj olurken aracın üstünde batarya dolum halkası
        if (chargingRatio > 0) {
            ctx.fillStyle = "rgba(6, 24, 44, 0.85)";
            ctx.beginPath();
            ctx.roundRect(-22, -64, 44, 15, 7);
            ctx.fill();
            ctx.fillStyle = "#2ee59d";
            ctx.font = "700 9px 'Plus Jakarta Sans', sans-serif";
            ctx.textAlign = "center";
            ctx.textBaseline = "middle";
            const pct = Math.min(100, Math.round(25 + chargingRatio * 75));
            ctx.fillText(`⚡ %${pct}`, 0, -56);
        }

        // Tekerlekler
        [-34, 34].forEach((wx) => {
            ctx.save();
            ctx.translate(wx, -8);
            ctx.fillStyle = "#06182c";
            ctx.beginPath();
            ctx.arc(0, 0, 11, 0, Math.PI * 2);
            ctx.fill();
            ctx.strokeStyle = "#38bdf8";
            ctx.lineWidth = 1.6;
            ctx.beginPath();
            ctx.arc(0, 0, 6.5, 0, Math.PI * 2);
            ctx.stroke();

            ctx.rotate(wheelRot);
            ctx.strokeStyle = "rgba(226, 232, 240, 0.65)";
            ctx.lineWidth = 1.3;
            for (let s = 0; s < 3; s++) {
                ctx.rotate((Math.PI * 2) / 3);
                ctx.beginPath();
                ctx.moveTo(0, 0);
                ctx.lineTo(6, 0);
                ctx.stroke();
            }
            ctx.restore();
        });

        ctx.restore();
    };

    let wheelAngle = 0;

    const frame = (now) => {
        const elapsed = (now - startTime) % loopMs;
        const p = elapsed / loopMs; // 0..1

        ctx.clearRect(0, 0, width, height);

        const roadY = height - 46;
        const stationX = width < 992 ? width * 0.68 : width * 0.58;

        // Uzak ufuk çizgisi (yalnızca orta-sağ açık alanda)
        ctx.fillStyle = "rgba(4, 16, 31, 0.30)";
        ctx.beginPath();
        ctx.moveTo(0, roadY);
        ctx.lineTo(0, roadY - 14);
        ctx.quadraticCurveTo(width * 0.45, roadY - 26, width * 0.78, roadY - 18);
        ctx.lineTo(width, roadY - 12);
        ctx.lineTo(width, roadY);
        ctx.closePath();
        ctx.fill();

        // Sadece orta-sağ açık koridorda hafif enerji parçacıkları
        particles.forEach((pt) => {
            const px = (0.50 + ((pt.x + (now * 0.00001 * pt.speed * 10)) % 0.48)) * width;
            const py = pt.y * (roadY - 30);
            ctx.fillStyle = `rgba(56, 189, 248, ${pt.alpha * 0.65})`;
            ctx.beginPath();
            ctx.arc(px, py, pt.r, 0, Math.PI * 2);
            ctx.fill();
        });

        // Rüzgar türbinleri istasyonun hemen sağında, telemetri kartının dışında/arkasında kalabalık yapmadan
        const turbineSpin = now * 0.0014;
        drawWindTurbine(stationX + 128, roadY - 16, 0.68, turbineSpin);
        drawWindTurbine(stationX + 158, roadY - 18, 0.54, turbineSpin + 1.3);

        // Alt otoyol şeridi (butonların altında temiz bir sahne hattı)
        ctx.fillStyle = "rgba(4, 15, 29, 0.90)";
        ctx.fillRect(0, roadY, width, height - roadY);
        ctx.strokeStyle = "rgba(0, 168, 232, 0.38)";
        ctx.lineWidth = 1.5;
        ctx.beginPath();
        ctx.moveTo(0, roadY);
        ctx.lineTo(width, roadY);
        ctx.stroke();

        // Yol şerit çizgileri
        const dashOffset = (now * 0.06) % 64;
        ctx.strokeStyle = "rgba(148, 163, 184, 0.25)";
        ctx.lineWidth = 2.5;
        ctx.setLineDash([28, 36]);
        ctx.lineDashOffset = -dashOffset;
        ctx.beginPath();
        ctx.moveTo(0, roadY + (height - roadY) * 0.44);
        ctx.lineTo(width, roadY + (height - roadY) * 0.44);
        ctx.stroke();
        ctx.setLineDash([]);

        // Araç konumu ve şarj durumu
        let carX = stationX - 18;
        let chargingRatio = 0;
        let headlightAlpha = 0.85;
        let speedFactor = 0;

        if (p < 0.30) {
            // Yoldan gelip YİM istasyonuna yanaşma
            const t = easeInOutCubic(p / 0.30);
            carX = -90 + t * ((stationX - 18) + 90);
            speedFactor = 1 - t * 0.85;
            headlightAlpha = 0.9 - t * 0.4;
        } else if (p < 0.72) {
            // YİM istasyonunda şarj olma
            carX = stationX - 18;
            chargingRatio = (p - 0.30) / 0.42;
            speedFactor = 0;
            headlightAlpha = 0.35;
        } else {
            // Şarj tamamlanıp tekrar yola çıkış
            const t = easeInOutCubic((p - 0.72) / 0.28);
            carX = (stationX - 18) + t * (width + 130 - (stationX - 18));
            speedFactor = 0.2 + t * 1.1;
            headlightAlpha = 0.5 + t * 0.5;
        }

        wheelAngle += 0.14 * speedFactor;

        const port = drawYimStation(stationX, roadY + 2, chargingRatio);
        drawEvCar(carX, roadY + 4, wheelAngle, headlightAlpha, chargingRatio);

        // Şarj olurken kuleden araca akan parlak enerji kablosu ve nabız efekti
        if (chargingRatio > 0) {
            const carPortX = carX + 26;
            const carPortY = roadY - 20;
            ctx.save();
            ctx.strokeStyle = "#2ee59d";
            ctx.lineWidth = 2.6;
            ctx.shadowColor = "#2ee59d";
            ctx.shadowBlur = 10;
            ctx.beginPath();
            ctx.moveTo(port.portX, port.portY);
            ctx.quadraticCurveTo(port.portX - 10, roadY - 8, carPortX, carPortY);
            ctx.stroke();

            // Kablo boyunca akan enerji noktası
            const pulseT = (now % 900) / 900;
            const qx = (1 - pulseT) * (1 - pulseT) * port.portX + 2 * (1 - pulseT) * pulseT * (port.portX - 10) + pulseT * pulseT * carPortX;
            const qy = (1 - pulseT) * (1 - pulseT) * port.portY + 2 * (1 - pulseT) * pulseT * (roadY - 8) + pulseT * pulseT * carPortY;
            ctx.fillStyle = "#ffffff";
            ctx.beginPath();
            ctx.arc(qx, qy, 3.2, 0, Math.PI * 2);
            ctx.fill();
            ctx.restore();
        }

        requestAnimationFrame(frame);
    };

    requestAnimationFrame(frame);
}

function initTariffCalculator() {
    const kwhSlider = document.getElementById("calcKwhSlider");
    const tariffSelect = document.getElementById("calcTariffSelect");
    const kwhOutput = document.getElementById("calcKwhValue");
    const costOutput = document.getElementById("calcTotalCost");
    const timeOutput = document.getElementById("calcEstTime");
    const co2Output = document.getElementById("calcCo2Saved");

    if (!kwhSlider || !tariffSelect) return;

    const updateCalc = () => {
        const kwh = parseFloat(kwhSlider.value || "40");
        const selectedOption = tariffSelect.options[tariffSelect.selectedIndex];
        const unitPrice = parseFloat(selectedOption.getAttribute("data-price") || "10.99");
        const powerKw = parseFloat(selectedOption.getAttribute("data-power") || "60");

        const total = (kwh * unitPrice).toFixed(2);
        const minutes = Math.max(5, Math.round((kwh / powerKw) * 60));
        const co2Kg = (kwh * 0.42).toFixed(1);

        if (kwhOutput) kwhOutput.textContent = `${kwh} kWh`;
        if (costOutput) costOutput.textContent = `${total} ₺`;
        if (timeOutput) timeOutput.textContent = `~${minutes} dk`;
        if (co2Output) co2Output.textContent = `${co2Kg} kg CO₂ tasarrufu`;
    };

    kwhSlider.addEventListener("input", updateCalc);
    tariffSelect.addEventListener("change", updateCalc);
    updateCalc();
}

function initStationFilters() {
    const cityFilter = document.getElementById("filterIl");
    const typeFilter = document.getElementById("filterElektrik");
    const statusFilter = document.getElementById("filterDurum");
    if (!cityFilter || !typeFilter || !statusFilter) return;

    const cards = document.querySelectorAll("[data-station-card]");

    // Makine durumu: sayfadaki kartları gizler / gösterir
    const applyStatus = () => {
        const durum = statusFilter.value;
        cards.forEach(card => {
            const durumlar = (card.getAttribute("data-durumlar") || "").split(",");
            card.style.display = (!durum || durumlar.includes(durum)) ? "" : "none";
        });
    };

    // Şehir ve elektrik türü: sayfayı yeni filtreyle sunucudan tekrar ister
    const reloadPage = () => {
        const params = new URLSearchParams();
        if (cityFilter.value) params.set("Il", cityFilter.value);
        if (typeFilter.value) params.set("ElektrikTuru", typeFilter.value);
        if (statusFilter.value) params.set("Durum", statusFilter.value);
        const query = params.toString();
        window.location.href = window.location.pathname + (query ? "?" + query : "");
    };

    cityFilter.addEventListener("change", reloadPage);
    typeFilter.addEventListener("change", reloadPage);
    statusFilter.addEventListener("change", applyStatus);

    // Sayfa yenilenince seçili makine durumunu koru
    statusFilter.value = new URLSearchParams(window.location.search).get("Durum") || "";
    applyStatus();
}

function initCouponCopy() {
    document.querySelectorAll("[data-copy-coupon]").forEach(btn => {
        btn.addEventListener("click", () => {
            const code = btn.getAttribute("data-copy-coupon");
            if (!code) return;
            navigator.clipboard?.writeText(code);
            const original = btn.innerHTML;
            btn.innerHTML = `<span>✓ ${code} Kopyalandı</span>`;
            setTimeout(() => { btn.innerHTML = original; }, 1800);
        });
    });
}

// ===== Ana sayfa arka plan videosu =====
(function () {
    var hero = document.querySelector('.zes-hero');
    if (!hero) return;

    var video = document.createElement('video');
    video.src = '/video/hero.mp4';
    video.autoplay = true;
    video.muted = true;      // sessiz (tarayıcılar sesli otomatik oynatmaya izin vermez)
    video.loop = true;       // sürekli döner
    video.playsInline = true;
    video.className = 'zes-hero-video';
    hero.prepend(video);

    // Sağ altta YİM yazısı
    var marka = document.createElement('div');
    marka.className = 'zes-hero-marka';
    marka.textContent = 'YİM';
    hero.appendChild(marka);
})();

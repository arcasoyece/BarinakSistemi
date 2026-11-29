/* ==========================================================================
   ADMİN SAYFALARI
   - Panel: istatistikleri AJAX ile JSON olarak çek, kartlara ve çubuklara yaz
   - Kullanıcılar: barınak onayı ve hesap aktifliği AJAX ile değiştir
   ========================================================================== */
$(function () {

    /* ======================================================================
       1) PANEL İSTATİSTİKLERİ
       ====================================================================== */
    function istatistikleriYukle() {
        if (!$("#istatistikKartlari").length) return; // Panel sayfasında değilsek çık

        $.getJSON("/Panel/Istatistik", function (veri) {
            // Her kartta data-alan="toplamHayvan" gibi bir özellik var.
            // JSON'daki aynı isimli değeri o kartın içine yazıyoruz.
            $("[data-alan]").each(function () {
                const alan = $(this).data("alan");
                $(this).text(veri[alan]);
            });

            // Tür dağılımı: her tür için JavaScript ile bir çubuk (progress bar) oluştur
            const kutu = $("#turDagilimi").empty().removeClass("text-muted small");
            const enBuyuk = Math.max(1, ...veri.turDagilimi.map(t => t.adet));

            veri.turDagilimi.forEach(function (t) {
                const satir = $(`
                    <div class="mb-2">
                        <div class="d-flex justify-content-between small"><span class="tur-adi"></span><span>${t.adet}</span></div>
                        <div class="progress" style="height:10px">
                            <div class="progress-bar bg-ana" style="width:${(t.adet / enBuyuk) * 100}%"></div>
                        </div>
                    </div>`);
                satir.find(".tur-adi").text(t.tur); // .text(): tür adındaki HTML çalıştırılmasın
                kutu.append(satir);
            });
        }).fail(function () {
            bildirimGoster("İstatistikler yüklenemedi.", "danger");
        });
    }

    istatistikleriYukle();
    $("#istatistikYenile").on("click", istatistikleriYukle);

    /* ======================================================================
       2) BARINAK ONAYLA / ONAYI KALDIR
       ====================================================================== */
    $(document).on("click", ".btn-onay", function () {
        const buton = $(this);

        $.post("/Kullanici/OnayDegistir", { id: buton.data("id") }).done(function (cevap) {
            if (!cevap.basarili) { bildirimGoster(cevap.mesaj, "danger"); return; }

            // DOM: butonun rengini ve yazısını yeni duruma göre değiştir
            buton.toggleClass("btn-success", cevap.onayli)
                 .toggleClass("btn-outline-warning", !cevap.onayli)
                 .text(cevap.onayli ? "✔ Onaylı" : "⏳ Onayla");
            bildirimGoster(cevap.mesaj, "success");
        });
    });

    /* ======================================================================
       3) HESABI AKTİF / PASİF YAP
       ====================================================================== */
    $(document).on("click", ".btn-aktiflik", function () {
        const buton = $(this);
        const pasifYapilacak = buton.text().trim() === "Aktif";
        if (pasifYapilacak && !confirm("Bu hesap askıya alınsın mı? Kullanıcı giriş yapamayacak.")) return;

        $.post("/Kullanici/AktiflikDegistir", { id: buton.data("id") }).done(function (cevap) {
            if (!cevap.basarili) { bildirimGoster(cevap.mesaj, "danger"); return; }

            buton.toggleClass("btn-outline-secondary", cevap.aktif)
                 .toggleClass("btn-danger", !cevap.aktif)
                 .text(cevap.aktif ? "Aktif" : "Askıda");
            bildirimGoster(cevap.mesaj, cevap.aktif ? "success" : "secondary");
        });
    });
});

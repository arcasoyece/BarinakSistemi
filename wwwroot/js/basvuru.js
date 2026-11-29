/* ==========================================================================
   BAŞVURU İŞLEMLERİ (3 farklı sayfada kullanılır)
   - Hayvan Detay   : Başvuru penceresi, karakter sayacı, AJAX ile gönderme
   - Başvurularım   : AJAX ile iptal
   - Gelen Başvurular (Barınak): AJAX ile Onayla / Reddet, durum filtresi
   Her blok, ilgili eleman sayfada yoksa hiçbir şey yapmaz.
   ========================================================================== */
$(function () {

    /* ======================================================================
       1) BAŞVURU FORMU (Hayvan Detay sayfası)
       ====================================================================== */

    // Karakter sayacı: her tuşta yazılan karakter sayısını göster, 20'den azsa butonu kapalı tut
    $("#basvuruMesaj").on("input", function () {
        const uzunluk = $(this).val().trim().length;
        $("#karakterSayac").text(uzunluk);
        $("#basvuruGonder").prop("disabled", uzunluk < 20);
        $("#basvuruHata").text("");
    });

    $("#basvuruFormu").on("submit", function (e) {
        e.preventDefault(); // Normal form gönderimini (sayfa yenilenmesini) durdur, AJAX ile göndereceğiz

        const buton = $("#basvuruGonder");
        buton.prop("disabled", true).text("Gönderiliyor...");

        $.post("/Basvuru/Yap", $(this).serialize())
            .done(function (cevap) {
                if (cevap.basarili) {
                    // Pencereyi kapat
                    bootstrap.Modal.getInstance(document.getElementById("basvuruModal")).hide();
                    // DOM: "Sahiplenmek İstiyorum" butonunu pasif "Başvurunuz alındı" butonuyla değiştir
                    $("#basvuruAcButon").replaceWith('<button class="btn btn-secondary btn-lg" disabled>Başvurunuz alındı</button>');
                    bildirimGoster(cevap.mesaj, "success");
                } else {
                    $("#basvuruHata").text(cevap.mesaj);
                    buton.prop("disabled", false).text("Gönder");
                }
            })
            .fail(function () {
                $("#basvuruHata").text("Bir hata oluştu, tekrar deneyin.");
                buton.prop("disabled", false).text("Gönder");
            });
    });

    /* ======================================================================
       2) BAŞVURU İPTAL (Başvurularım sayfası)
       ====================================================================== */
    $(document).on("click", ".btn-basvuru-iptal", function () {
        if (!confirm("Başvurunuzu iptal etmek istediğinize emin misiniz?")) return;

        const id = $(this).data("id");

        $.post("/Basvuru/IptalEt", { id: id }).done(function (cevap) {
            if (cevap.basarili) {
                // Kartı yavaşça gizle, sonra DOM'dan tamamen kaldır
                $("#basvuru-" + id).fadeOut(300, function () { $(this).remove(); });
                bildirimGoster(cevap.mesaj, "secondary");
            } else {
                bildirimGoster(cevap.mesaj, "danger");
            }
        });
    });

    /* ======================================================================
       3) ONAYLA / REDDET (Barınak - Gelen Başvurular sayfası)
       ====================================================================== */

    // Satırın durum rozetini ve butonlarını günceller
    function satiriGuncelle(satir, durum) {
        const ayar = {
            "Onaylandi": { renk: "success", metin: "Onaylandı" },
            "Reddedildi": { renk: "danger", metin: "Reddedildi" }
        }[durum];

        satir.attr("data-durum", durum);
        satir.find(".durum-hucre").html(`<span class="badge bg-${ayar.renk}">${ayar.metin}</span>`);
        satir.find(".karar-hucre").empty(); // Karar verildi, butonlara gerek yok
        // Kısa bir renk vurgusu ile kullanıcının dikkatini çek
        satir.addClass("satir-vurgu");
        setTimeout(function () { satir.removeClass("satir-vurgu"); }, 1500);
    }

    $(document).on("click", ".btn-basvuru-karar", function () {
        const buton = $(this);
        const id = buton.data("id");
        const durum = buton.data("durum");

        const soru = durum === "Onaylandi"
            ? "Bu başvuruyu onaylarsanız hayvan sahiplendirildi olarak işaretlenecek ve diğer bekleyen başvurular reddedilecek. Devam edilsin mi?"
            : "Bu başvuru reddedilsin mi?";
        if (!confirm(soru)) return;

        buton.closest("td").find("button").prop("disabled", true);

        $.post("/Basvuru/DurumGuncelle", { id: id, durum: durum })
            .done(function (cevap) {
                if (!cevap.basarili) {
                    bildirimGoster(cevap.mesaj, "danger");
                    buton.closest("td").find("button").prop("disabled", false);
                    return;
                }
                satiriGuncelle($("#basvuru-" + id), cevap.durum);

                // Sunucunun otomatik reddettiği diğer başvuruları da ekranda güncelle
                cevap.otomatikReddedilenler.forEach(function (digerId) {
                    satiriGuncelle($("#basvuru-" + digerId), "Reddedildi");
                });

                bildirimGoster(cevap.mesaj, durum === "Onaylandi" ? "success" : "secondary");
            })
            .fail(function () {
                bildirimGoster("İşlem başarısız.", "danger");
                buton.closest("td").find("button").prop("disabled", false);
            });
    });

    // Durum filtresi: satırların data-durum özelliğine bakarak göster/gizle (sunucuya gitmez)
    $("#durumFiltre button").on("click", function () {
        $("#durumFiltre button").removeClass("active");
        $(this).addClass("active");

        const secilen = $(this).data("durum");
        $("tr[data-durum]").each(function () {
            $(this).toggle(!secilen || $(this).attr("data-durum") === secilen);
        });
    });
});

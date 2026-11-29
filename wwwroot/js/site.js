/* ==========================================================================
   SITE.JS - Her sayfada yüklenen ortak JavaScript
   ---------------------------------------------------------------------------
   KAVRAMLAR:
   - DOM (Document Object Model): Tarayıcının HTML sayfasını ağaç yapısında
     tuttuğu modeldir. JavaScript bu ağaca erişip eleman ekleyebilir, silebilir,
     metnini/rengini değiştirebilir. Sayfayı yenilemeden ekranın değişmesi
     bu sayede olur.
   - jQuery: DOM işlemlerini ve AJAX'ı kısaltan bir JavaScript kütüphanesi.
     $("#favoriSayac") -> id'si favoriSayac olan elemanı bulur.
   - AJAX: Sayfayı yenilemeden arka planda sunucuya istek atıp cevabı almak.
     $.get(...) / $.post(...) ile yapıyoruz.
   ========================================================================== */

// $(function(){...}) = Sayfa (DOM) tamamen yüklendiğinde çalıştır
$(function () {

    /* ----------------------------------------------------------------------
       1) CSRF KORUMASI
       Layout'taki gizli formdan güvenlik anahtarını okuyup TÜM jQuery AJAX
       isteklerinin başlığına (header) ekliyoruz. Sunucudaki
       [ValidateAntiForgeryToken] bu anahtarı görmezse isteği reddeder.
       Böylece başka bir site, kullanıcının adına bizim sunucumuza istek atamaz.
       ---------------------------------------------------------------------- */
    const token = $("#csrfForm input[name='__RequestVerificationToken']").val();
    $.ajaxSetup({
        headers: { "RequestVerificationToken": token }
    });

    /* ----------------------------------------------------------------------
       2) FAVORİ SAYACI (sadece Kullanıcı rolünde menüde #favoriSayac vardır)
       Sayfa açılınca sunucudan kaç favori olduğunu öğrenip menüye yazar.
       ---------------------------------------------------------------------- */
    if ($("#favoriSayac").length) {           // .length > 0 ise eleman sayfada var demektir
        $.get("/Favori/Sayi", function (cevap) {
            $("#favoriSayac").text(cevap.toplam);
        });
    }

    /* ----------------------------------------------------------------------
       3) FAVORİYE EKLE / ÇIKAR (kalp butonu)
       $(document).on("click", ".btn-favori", ...) yazdık, $(".btn-favori").click
       DEĞİL. Neden? AJAX filtreleme ile kartlar SONRADAN sayfaya ekleniyor;
       document üzerinden dinlersek sonradan gelen butonlar da çalışır
       (buna "event delegation" denir).
       ---------------------------------------------------------------------- */
    $(document).on("click", ".btn-favori", function (e) {
        e.preventDefault();
        const buton = $(this);
        const hayvanId = buton.data("hayvan-id"); // HTML'deki data-hayvan-id="5" değerini okur

        buton.prop("disabled", true); // Çift tıklamayı engelle

        $.post("/Favori/Degistir", { hayvanId: hayvanId })
            .done(function (cevap) {
                if (!cevap.basarili) {
                    bildirimGoster(cevap.mesaj, "danger");
                    return;
                }
                // DOM: kalbin içini doldur / boşalt
                buton.toggleClass("aktif", cevap.favoride);
                buton.find("i")
                    .toggleClass("bi-heart-fill", cevap.favoride)
                    .toggleClass("bi-heart", !cevap.favoride);

                // Menüdeki sayacı güncelle
                $("#favoriSayac").text(cevap.toplam);

                // Favorilerim sayfasındaysak kartı ekrandan kaldır
                if (!cevap.favoride && buton.closest("[data-favori-sayfasi]").length) {
                    buton.closest(".favori-kart").fadeOut(300, function () {
                        $(this).remove();
                        if ($(".favori-kart").length === 0) $("#favoriBos").removeClass("d-none");
                    });
                }

                bildirimGoster(cevap.favoride ? "Favorilere eklendi ❤️" : "Favorilerden çıkarıldı", "secondary");
            })
            .fail(function () {
                bildirimGoster("İşlem yapılamadı. Oturumunuz kapanmış olabilir.", "danger");
            })
            .always(function () {
                buton.prop("disabled", false);
            });
    });

    /* ----------------------------------------------------------------------
       4) ONAY SORAN FORMLAR
       data-onay="..." özelliği olan bir form gönderilmeden önce tarayıcının
       onay penceresi açılır. "İptal" denirse form gönderilmez.
       ---------------------------------------------------------------------- */
    $(document).on("submit", "form[data-onay]", function (e) {
        if (!confirm($(this).data("onay"))) {
            e.preventDefault(); // Formun gönderilmesini durdur
        }
    });
});

/* --------------------------------------------------------------------------
   ORTAK BİLDİRİM FONKSİYONU (Toast)
   AJAX işlemlerinden sonra sağ altta birkaç saniye görünen küçük mesaj kutusu.
   DOM örneği: HTML elemanını JavaScript ile SIFIRDAN oluşturup sayfaya ekliyoruz.
   Diğer JS dosyaları da bu fonksiyonu kullanır.
   -------------------------------------------------------------------------- */
function bildirimGoster(mesaj, renk) {
    renk = renk || "success";
    const toast = $(`
        <div class="toast align-items-center text-bg-${renk} border-0" role="alert">
            <div class="d-flex">
                <div class="toast-body"></div>
                <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>
            </div>
        </div>`);
    // .text() kullanıyoruz (.html() değil): mesajın içindeki olası HTML kodu çalıştırılmasın (XSS koruması)
    toast.find(".toast-body").text(mesaj);
    $("#bildirimAlani").append(toast);

    const bsToast = new bootstrap.Toast(toast[0], { delay: 3500 });
    bsToast.show();
    toast.on("hidden.bs.toast", function () { toast.remove(); }); // Kapanınca DOM'dan sil
}

/* ==========================================================================
   HAYVAN YÖNETİMİ (Barınak ve Admin)
   - Ekle/Düzenle formunda canlı fotoğraf önizleme (DOM)
   - Hayvanlarım ve İlan Denetimi tablolarında AJAX ile silme
   ========================================================================== */
$(function () {

    /* 1) CANLI FOTOĞRAF ÖNİZLEME
       URL kutusuna yazıldıkça <img> etiketinin src'sini değiştiriyoruz.
       Resim yüklenemezse (bozuk link) "Fotoğraf yok" yazısına dönüyoruz. */
    const onizleme = $("#fotoOnizleme");
    const fotoYok = $("#fotoYok");

    $("#fotoUrl").on("input", function () {
        const url = $(this).val().trim();
        if (url.startsWith("http")) {
            onizleme.attr("src", url);
        } else {
            onizleme.addClass("d-none").attr("src", "");
            fotoYok.removeClass("d-none");
        }
    });
    onizleme.on("load", function () {         // Resim başarıyla yüklendi
        onizleme.removeClass("d-none");
        fotoYok.addClass("d-none");
    });
    onizleme.on("error", function () {        // Resim yüklenemedi
        onizleme.addClass("d-none");
        fotoYok.removeClass("d-none");
    });

    /* 2) AJAX İLE SİLME
       Butonun data-id ve data-ad özelliklerinden hangi hayvan olduğunu okuyoruz. */
    $(document).on("click", ".btn-hayvan-sil", function () {
        const id = $(this).data("id");
        const ad = $(this).data("ad");

        if (!confirm(`"${ad}" ilanı silinsin mi? Bu işlem geri alınamaz; ilana ait başvurular da silinir.`))
            return;

        $.post("/Hayvan/Sil", { id: id })
            .done(function (cevap) {
                if (cevap.basarili) {
                    // Satırı kırmızıya boyayıp kaybolarak kaldır
                    $("#satir-" + id).addClass("table-danger").fadeOut(400, function () { $(this).remove(); });
                    bildirimGoster(cevap.mesaj, "success");
                } else {
                    bildirimGoster(cevap.mesaj, "danger");
                }
            })
            .fail(function () {
                bildirimGoster("Silme işlemi yapılamadı (yetkiniz olmayabilir).", "danger");
            });
    });
});

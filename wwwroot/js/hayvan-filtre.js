/* ==========================================================================
   HAYVAN FİLTRE - AJAX ile sayfa yenilenmeden filtreleme
   Akış:
     1) Kullanıcı bir açılır listeyi değiştirir veya arama kutusuna yazar.
     2) jQuery formdaki değerleri toplayıp GET /Hayvan/Filtrele?... isteği atar.
     3) Sunucu sadece kartların HTML'ini (PartialView) döndürür.
     4) Bu HTML #hayvanListesi kutusunun içine konur (eski kartlar silinir).
   ========================================================================== */
$(function () {
    const form = $("#filtreFormu");
    let beklemeZamanlayici = null;
    let sonIstek = null;

    function filtrele() {
        // Önceki istek hâlâ sürüyorsa iptal et (hızlı yazarken eski cevap yenisinin üstüne yazmasın)
        if (sonIstek) sonIstek.abort();

        $("#yukleniyor").removeClass("d-none");
        $("#hayvanListesi").css("opacity", 0.5);

        sonIstek = $.ajax({
            url: "/Hayvan/Filtrele",
            type: "GET",
            data: form.serialize(), // "arama=pam&turId=1&sehir=&cinsiyet=" şeklinde metne çevirir
            success: function (html) {
                $("#hayvanListesi").html(html); // DOM: listenin içeriğini tamamen değiştir
                // Kaç kart geldiğini sayıp başlıktaki sayıyı güncelle
                $("#sonucSayisi").text($("#hayvanListesi .hayvan-kart").length);
            },
            error: function (xhr, durum) {
                if (durum !== "abort") bildirimGoster("Liste yüklenemedi.", "danger");
            },
            complete: function () {
                $("#yukleniyor").addClass("d-none");
                $("#hayvanListesi").css("opacity", 1);
            }
        });
    }

    // Açılır listeler değişince hemen filtrele
    form.find("select").on("change", filtrele);

    // Arama kutusu: her harfte istek atmamak için yazmayı bırakınca 400 ms sonra filtrele ("debounce")
    form.find("input[name='arama']").on("input", function () {
        clearTimeout(beklemeZamanlayici);
        beklemeZamanlayici = setTimeout(filtrele, 400);
    });

    // Temizle: tüm alanları sıfırla ve listeyi baştan getir
    $("#filtreTemizle").on("click", function () {
        form[0].reset();
        filtrele();
    });
});

/* ==========================================================================
   KAYIT SAYFASI
   - AJAX: E-posta kutusundan çıkınca bu e-postanın kayıtlı olup olmadığını sor
   - DOM : Hesap türüne göre etiket metnini ve bilgi kutusunu değiştir
   - DOM : Şifre gücü çubuğu
   ========================================================================== */
$(function () {
    let emailKullaniliyor = false;

    /* 1) AJAX E-POSTA KONTROLÜ
       "blur" olayı: kullanıcı kutudan çıkıp başka yere tıkladığında tetiklenir. */
    $("#Email").on("blur", function () {
        const email = $(this).val().trim();
        const durum = $("#emailDurum");

        if (email === "" || !email.includes("@")) {
            durum.text("");
            return;
        }

        durum.removeClass("text-danger text-success").addClass("text-muted").text("Kontrol ediliyor...");

        $.get("/Hesap/EmailKontrol", { email: email }, function (cevap) {
            emailKullaniliyor = cevap.kullaniliyor;
            if (cevap.kullaniliyor) {
                durum.removeClass("text-muted").addClass("text-danger").text("✖ Bu e-posta zaten kayıtlı.");
            } else {
                durum.removeClass("text-muted").addClass("text-success").text("✔ Bu e-posta kullanılabilir.");
            }
        });
    });

    // Kullanıcı e-postayı değiştirmeye başlarsa eski sonucu unut
    $("#Email").on("input", function () {
        emailKullaniliyor = false;
        $("#emailDurum").text("");
    });

    // E-posta kayıtlıysa formu göndermeyi engelle (asıl kontrol yine sunucuda yapılıyor)
    $("#kayitFormu").on("submit", function (e) {
        if (emailKullaniliyor) {
            e.preventDefault();
            $("#Email").trigger("focus");
        }
    });

    /* 2) HESAP TÜRÜNE GÖRE FORMU DEĞİŞTİR */
    function hesapTuruGuncelle() {
        const barinakMi = $("input[name='HesapTuru']:checked").val() === "Barinak";
        $("#adEtiketi").text(barinakMi ? "Barınak Adı" : "Ad Soyad");
        $("#barinakBilgi").toggleClass("d-none", !barinakMi);
    }
    $("input[name='HesapTuru']").on("change", hesapTuruGuncelle);
    hesapTuruGuncelle(); // Sayfa açılırken bir kez çalıştır (hata sonrası form geri gelirse doğru görünsün)

    /* 3) ŞİFRE GÜCÜ: uzunluk, büyük harf, rakam, özel karakter için puan ver */
    $("#Sifre").on("input", function () {
        const s = $(this).val();
        let puan = 0;
        if (s.length >= 6) puan++;
        if (s.length >= 10) puan++;
        if (/[A-ZÇĞİÖŞÜ]/.test(s)) puan++;
        if (/[0-9]/.test(s)) puan++;
        if (/[^A-Za-z0-9ÇĞİÖŞÜçğıöşü]/.test(s)) puan++;

        const yuzde = (puan / 5) * 100;
        const renk = puan <= 2 ? "bg-danger" : puan <= 3 ? "bg-warning" : "bg-success";
        $("#sifreGucCubuk")
            .css("width", yuzde + "%")
            .removeClass("bg-danger bg-warning bg-success")
            .addClass(renk);
    });
});

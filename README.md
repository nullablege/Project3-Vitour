# Project3 - Vitour

Bu proje, M&Y Yazılım Eğitim Akademi Danışmanlık bünyesinde düzenlenen ve Murat Yücedağ tarafından verilen **.Net Core Full Stack Bootcamp** eğitiminin 3. Case çalışması olarak geliştirilmiştir. Proje, modern web geliştirme standartlarına uygun, ölçeklenebilir ve yenilikçi özellikler barındıran bir mimari ile inşa edilmiştir.

## 🚀 Proje Özeti ve Temel Özellikler

Vitour, kullanıcı etkileşimini yapay zeka ile denetleyen, çoklu dil desteğine sahip ve yüksek performanslı veri yönetimi sunan kapsamlı bir web uygulamasıdır. 

* **NoSQL Veritabanı Altyapısı:** Veri yönetimi ve depolama işlemleri için **MongoDB** kullanılmıştır. Esnek döküman yapısı sayesinde hızlı veri okuma/yazma operasyonları sağlanmıştır.
* **Yapay Zeka Destekli Yorum Moderasyonu:** Kullanıcılar tarafından yapılan her yorum, Google **Gemini API**'sine yönlendirilerek bir "toksisite (toxicite)" analizinden geçirilir. Yapay zeka tarafından verilen toksisite puanı 30'un altında olan yorumlar sisteme otomatik olarak dahil edilip yayımlanırken, bu sınırın üzerindeki yorumlar engellenir.
* **Çoklu Dil Desteği (Localization):** Uygulama, farklı coğrafyalardan kullanıcılara hitap edebilmek adına tam kapsamlı çoklu dil desteği (Globalization/Localization) barındırır.
* **Gelişmiş Admin Paneli:** Sistemin tüm modüllerinin (içerik yönetimi, kullanıcı denetimi, yorum moderasyon logları vb.) yönetilebildiği, tam entegre bir yönetim paneli bulunmaktadır.
* **Veri Sayfalama (Pagination):** Yüksek veri hacmine sahip listelemelerde performansı artırmak ve kullanıcı deneyimini iyileştirmek amacıyla sunucu taraflı (server-side) sayfalama yapısı kurgulanmıştır.
* **Tura Özel Rezervasyon Modülü:** Her bir tur paketi için bağımsız çalışan, tarih ve kontenjan kontrollü dinamik bir rezervasyon altyapısı kurgulanmıştır.
* **PDF Export ve Raporlama:** Sisteme düşen rezervasyon kayıtları PDF formatında dışa aktarılabilmektedir. Bu sayede rezervasyon verilerinin dökümü alınarak kolayca arşivlenmesi ve raporlanması sağlanmıştır.

## 🛠️ Kullanılan Teknolojiler ve Mimari Yaklaşım

* **Backend:** .NET Core
* **Veritabanı:** MongoDB
* **Yapay Zeka Entegrasyonu:** Google Gemini API
* **Mimari Prensipler:** Proje geliştirilirken Separation of Concerns (Kayıgıların Ayrılığı) ve Single Responsibility Principle (Tek Sorumluluk Prensibi) gibi modern yazılım mühendisliği standartları gözetilmiştir.


## ⚙️ Kurulum ve Çalıştırma

Projeyi yerel ortamınızda çalıştırmak için aşağıdaki adımları izleyebilirsiniz:

1. Repoyu klonlayın:
 ```bash
   git clone [https://github.com/nullablege/Project3-Vitour.git](https://github.com/nullablege/Project3-Vitour.git)
   ```
2. Review Toksisite Puanı için appsettings.json'da bulunan "ApiKey": "YOUR_GEMINI_API_KEY" kısmını doldurun

Ana Sayfa 
<img width="2559" height="1339" alt="image" src="https://github.com/user-attachments/assets/bbbf82ee-c5e5-446a-a499-ca2b015612f1" />

Turlar Sayfası 
<img width="2559" height="1338" alt="image" src="https://github.com/user-attachments/assets/e155f072-4f3d-4b0c-a3d3-f4180cdf3275" />
<img width="2555" height="1340" alt="image" src="https://github.com/user-attachments/assets/d8a34ba0-bd49-4645-aff0-58ffcf75a291" />

Tur Detay Sayfası 
<img width="2554" height="1339" alt="image" src="https://github.com/user-attachments/assets/f3449706-eac5-4c75-ab0e-cefdc6b08cf4" />
Rezervasyon Modülü ve Başarı mesajı
<img width="2555" height="1336" alt="image" src="https://github.com/user-attachments/assets/d2ee8e2a-364f-4902-8826-3c9c6cd25640" />
<img width="2559" height="1344" alt="image" src="https://github.com/user-attachments/assets/0c47a421-653c-457f-a9eb-84fb06da998f" />
<img width="2553" height="1340" alt="image" src="https://github.com/user-attachments/assets/a1276aa3-2093-48ef-8285-bad35c1d649e" />
Tur Planı Sayfası 
<img width="2556" height="1338" alt="image" src="https://github.com/user-attachments/assets/20cde6a5-72f1-40e4-8154-cb3411e8692c" />
Tur Konum Sayfası
<img width="2556" height="1353" alt="image" src="https://github.com/user-attachments/assets/bdd23194-910a-426a-9a3b-b72caa1f8559" />
Tur Değerlendirme Sayfası
<img width="2556" height="1347" alt="image" src="https://github.com/user-attachments/assets/a1cd9e44-7282-4eed-a7e0-11d024f3884f" />
Tur Galeri Sayfası 
<img width="2558" height="1339" alt="image" src="https://github.com/user-attachments/assets/b143ef21-4c44-43f4-a77d-b2add935e7d8" />

Yönetim Paneli 
Dashboard 
<img width="2555" height="1317" alt="image" src="https://github.com/user-attachments/assets/88e7da80-14bf-4b6a-a028-50fec1f0dd7d" />
Tur Sayfası 
<img width="2539" height="1331" alt="image" src="https://github.com/user-attachments/assets/f7417860-98ee-4509-958e-0290aa778d92" />
Tur Ekleme / Düzenleme
<img width="2555" height="1336" alt="image" src="https://github.com/user-attachments/assets/ad50476b-9d53-4cbb-b17a-11b550a1fcdb" />
<img width="2528" height="1337" alt="image" src="https://github.com/user-attachments/assets/3c48de60-c429-4aaf-a03b-ee4bbdcffb1e" />

Rezervasyonlar Sayfası 
<img width="2554" height="1330" alt="image" src="https://github.com/user-attachments/assets/5229bebf-c1cf-418f-b9bf-0c820dfffb24" />

Örnek Export Edilen Rezervasyon PDF'i 
<img width="2556" height="1339" alt="image" src="https://github.com/user-attachments/assets/7cacd5bd-06aa-4c31-a7fa-61f47ba99577" />

Değerlendirmeler Sayfası ( Gemini API Key girildiği zaman otomatik approve / reject ) 
<img width="2554" height="1336" alt="image" src="https://github.com/user-attachments/assets/019b0554-a75a-4af0-86f7-f7f5be5f9602" />

Activities Sayfası 
<img width="2557" height="1337" alt="image" src="https://github.com/user-attachments/assets/7c794f33-9897-4a1d-ae34-a759f25fd65e" />

Activities Düzenleme Sayfası 
<img width="2558" height="1332" alt="image" src="https://github.com/user-attachments/assets/0d741580-df11-45bf-a4a2-cf43a3f7f271" />

Adventures Sayfası 
<img width="2559" height="1347" alt="image" src="https://github.com/user-attachments/assets/7f8a8b4c-5fad-4e4c-979c-2808733b7970" />

Adventures Ekleme / Düzenleme Sayfası 
<img width="2556" height="1328" alt="image" src="https://github.com/user-attachments/assets/85a32e8c-b6e0-4499-bf67-24fc88a8c43f" />

Destinations Sayfası 
<img width="2559" height="1344" alt="image" src="https://github.com/user-attachments/assets/71d7cb11-94fb-4441-ac6b-d12ba81850e6" />

Destinations Ekleme / Düzenleme Sayfası 
<img width="2559" height="1335" alt="image" src="https://github.com/user-attachments/assets/e702bc18-0df6-4238-8c9a-101f4f9f9e91" />

Offer Package Sayfası 
<img width="2554" height="1331" alt="image" src="https://github.com/user-attachments/assets/a271982f-540e-415c-898a-458ed1fcd5c5" />

Offer Package Ekleme / Düzenleme Sayfası 
<img width="2559" height="1325" alt="image" src="https://github.com/user-attachments/assets/1efae1d4-c498-482a-8976-8502066c645b" />

Hero Sliders Sayfası 
<img width="2559" height="1331" alt="image" src="https://github.com/user-attachments/assets/d4771ebf-6c38-4b49-9adf-54adc1902d9b" />

Hero Sliders Ekleme / Düzenleme Sayfası 
<img width="2551" height="1336" alt="image" src="https://github.com/user-attachments/assets/ec558c4f-ac07-454e-8c5d-3caaa2b86ca9" />

Blogs Sayfası 
<img width="2547" height="1327" alt="image" src="https://github.com/user-attachments/assets/deccb7b7-9dac-438d-99e7-4841e3202041" />

Blogs Ekleme / Düzenleme Sayfası ( QuillçJS Text Editor ) 
<img width="2536" height="1339" alt="image" src="https://github.com/user-attachments/assets/3e3b0909-2f16-4a33-886f-af2cd1b28a85" />

Brands Sayfası 
<img width="2557" height="1334" alt="image" src="https://github.com/user-attachments/assets/17d93d86-730f-4da4-942c-9b7afb0b289c" />

Brands Ekleme / Düzenleme Sayfası 
<img width="2546" height="1334" alt="image" src="https://github.com/user-attachments/assets/6a1fdd09-f8b5-4c09-8357-f456f48208cf" />

Testimonials Sayfası 
<img width="2559" height="1331" alt="image" src="https://github.com/user-attachments/assets/6d4659a2-3c3b-47c6-8c37-86fa3a048343" />

Testimonials Ekleme / Düzenleme Sayfası 
<img width="2548" height="1328" alt="image" src="https://github.com/user-attachments/assets/91588886-66c4-4afc-9815-642c6670d222" />

Social Medias Sayfası 
<img width="2554" height="1341" alt="image" src="https://github.com/user-attachments/assets/b9bd5e5a-fcf8-4dd9-922c-08d210d4cf78" />

Social Media Ekleme / Düzenleme Sayfası 
<img width="2537" height="1327" alt="image" src="https://github.com/user-attachments/assets/e240ff63-59ef-482f-a997-5590869f4728" />

Banner Contact Sayfası 
<img width="2529" height="1325" alt="image" src="https://github.com/user-attachments/assets/1f890dc1-28d5-49e9-ac3f-bcaa6d87ad6f" />

Counter Stats Sayfası 
<img width="2554" height="1331" alt="image" src="https://github.com/user-attachments/assets/f3acf11c-733a-44c3-9637-7bfbceb7440e" />



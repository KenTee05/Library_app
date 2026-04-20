# Library app

**Kirjasto-ohjelman esittely**

Tämä ohjelma on toteutettu C#:lla Windows Forms -sovelluksena, ja sen tarkoituksena on hallita kirjaston kirjoja yksinkertaisella käyttöliittymällä. Ohjelmassa voidaan lisätä, poistaa, hakea ja tallentaa kirjoja sekä tarkastella niiden saatavuutta.

Ohjelman rakenne perustuu olio-ohjelmointiin. Keskeisiä osia ovat luokat *Book*, *EBook*, *Library* sekä rajapinta *IReadable*.

**1. Book-luokka**

Book-luokka kuvaa tavallista kirjaa. Sillä on kolme ominaisuutta:

* Title (kirjan nimi)
* Author (kirjoittaja)
* Availability (saatavuus)

Luokassa on kaksi konstruktoria:

* tyhjä konstruktori
* konstruktori, joka ottaa parametrina nimen ja kirjoittajan

Lisäksi luokassa on metodi *GetDescription()*, joka palauttaa kirjan kuvauksen tekstinä. Tämä metodi on määritelty *virtual*-avainsanalla, jotta aliluokat voivat ylikirjoittaa sen.

**2. EBook-luokka**

EBook perii Book-luokan. Se on esimerkki perinnästä.

Lisäksi sillä on oma ominaisuus:

* FileSizeMB (tiedostokoko megatavuina)

EBook-luokka ylikirjoittaa *GetDescription()*-metodin, jotta se palauttaa tarkemman kuvauksen, jossa näkyy myös tiedostokoko.

**3. IReadable-rajapinta**

Rajapinta määrittelee metodin:

* GetDescription()

Sekä Book että EBook toteuttavat tämän rajapinnan. Tämä mahdollistaa sen, että ohjelma voi käsitellä eri tyyppisiä kirjoja samalla tavalla polymorfisesti.

**4. Library-luokka**

Library toimii tietorakenteena, joka säilyttää kirjat listassa.

Sen päätoiminnot:

* AddBook: lisää kirjan listaan
* GetBooks: palauttaa kirjalistan
* ClearBooks: tyhjentää listan

**5. Käyttöliittymä (Form1)**

Käyttöliittymä on toteutettu Windows Formsilla. Keskeinen komponentti on DataGridView, jossa kirjat näytetään taulukkomuodossa.

Ohjelman tärkeimmät toiminnot:

**Kirjojen lataaminen**

* Alussa ohjelma lisää valmiita kirjoja (sekä tavallisia että e-kirjoja)

**Kirjan lisääminen**

* Käyttäjä syöttää nimen ja kirjoittajan
* Jos kyseessä on e-kirja, annetaan myös tiedostokoko
* Kirja lisätään sekä listaan että taulukkoon

**Kirjan poistaminen**

* Käyttäjä valitsee rivit checkboxilla
* Valitut kirjat voidaan poistaa yhdellä painikkeella

**Lainaaminen**

* Checkboxia klikkaamalla kirjan tila muuttuu:

  * Available → Borrowed
  * E-kirjoilla säilyy merkintä "(E-Book)"

**Haku**

* Hakukenttä korostaa rivit, joissa nimi tai kirjailija vastaa hakua
* Haku aktivoituu, kun käyttäjä kirjoittaa vähintään 3 merkkiä

**Tilastot**
Ohjelma näyttää:

* kirjojen kokonaismäärän
* saatavilla olevat
* lainatut
* e-kirjojen määrän

**Tallennus ja lataus**

* Kirjat voidaan tallentaa tiedostoon (catalog.txt)
* Tiedot voidaan myös ladata takaisin ohjelmaan

**Lisätiedot**

* Tuplaklikkaamalla kirjaa näytetään sen tarkempi kuvaus

**Yhteenveto**

Ohjelma demonstroi keskeisiä olio-ohjelmoinnin käsitteitä:

* perintä (Book → EBook)
* rajapinnat (IReadable)
* polymorfismi (GetDescription)
* kapselointi (ominaisuudet ja metodit luokissa)

Lisäksi ohjelma näyttää, miten käyttöliittymä ja taustalogiikka yhdistetään käytännön sovelluksessa.

Tämä tekee ohjelmasta selkeän esimerkin pienestä mutta toimivasta kirjastojärjestelmästä.

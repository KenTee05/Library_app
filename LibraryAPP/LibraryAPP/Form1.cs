using System; // Yleisiä perustoimintoja, kuten tyypinmuunnokset ja perusluokat
using System.Drawing; // Käyttöliittymän väreihin ja ulkoasuun liittyvät asetukset
using System.IO; // Tiedostojen lukeminen ja kirjoittaminen
using System.Windows.Forms; // Windows Forms -käyttöliittymäkomponentit

namespace LibraryAPP // Sovelluksen nimiavaruus
{
    public partial class Form1 : Form // Pääikkuna, joka perii Windows Formsin Form-luokan
    {
        // Library-olio toimii sovelluksen varsinaisena "taustalistana",
        // johon kirjat tallennetaan ohjelman käytön aikana.
        Library library = new Library();

        public Form1() // Lomakkeen konstruktori
        {
            InitializeComponent(); // Luo ja alustaa designerissa määritellyt käyttöliittymäelementit
        }

        private void Form1_Load(object sender, EventArgs e) // Suoritetaan, kun lomake avataan ensimmäisen kerran
        {
            dgvBooks.AllowUserToAddRows = false; // Estetään käyttäjää lisäämästä tyhjiä rivejä suoraan taulukkoon
            dgvBooks.Columns.Clear(); // Varmistetaan, ettei taulukkoon jää vanhoja sarakemäärittelyjä

            dgvBooks.ColumnCount = 3; // Luodaan ensin kolme tekstipohjaista perussaraketta
            dgvBooks.Columns[0].Name = "Title"; // Kirjan nimi
            dgvBooks.Columns[1].Name = "Author"; // Kirjailijan nimi
            dgvBooks.Columns[2].Name = "Availability"; // Kirjan tämänhetkinen saatavuustila

            // Lisätään erillinen checkbox-sarake, jonka avulla käyttäjä voi valita rivejä
            // esimerkiksi poistamista tai lainaustilan muuttamista varten.
            DataGridViewCheckBoxColumn checkColumn = new DataGridViewCheckBoxColumn();
            checkColumn.Name = "Selected";
            checkColumn.HeaderText = "✔";
            dgvBooks.Columns.Add(checkColumn);

            dgvBooks.SelectionMode = DataGridViewSelectionMode.CellSelect; // Sallitaan yksittäisten solujen valinta
            dgvBooks.DefaultCellStyle.SelectionBackColor = Color.White; // Poistetaan oletusvalinnan sininen taustaväri
            dgvBooks.DefaultCellStyle.SelectionForeColor = Color.Black; // Teksti pysyy helposti luettavana valittaessa
            dgvBooks.RowHeadersVisible = false; // Piilotetaan rivinumeroalue selkeämmän ulkoasun vuoksi
            dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // Sarakkeet täyttävät koko taulukon leveyden

            txtFileSize.Enabled = false; // Tiedostokokoa kysytään vain silloin, kun lisätään e-kirja

            LoadBooks(); // Lisätään sovelluksen aloituskirjat
            UpdateStatistics(); // Päivitetään tilastolabelit vastaamaan nykyistä sisältöä
        }

        private void LoadBooks() // Lisää valmiit kirjat kirjastoon ja taulukkoon
        {
            library.ClearBooks(); // Tyhjennetään sisäinen kirjalista, jotta lataus alkaa puhtaasta tilanteesta
            dgvBooks.Rows.Clear(); // Tyhjennetään myös taulukon näkyvät rivit

            // Lisätään tavallisia kirjoja
            library.AddBook(new Book("The Name of the Wind", "Patrick Rothfuss"));
            library.AddBook(new Book("1984", "George Orwell"));
            library.AddBook(new Book("The Hobbit", "J.R.R. Tolkien"));
            library.AddBook(new Book("Dune", "Frank Herbert"));
            library.AddBook(new Book("Foundation", "Isaac Asimov"));

            // Lisätään e-kirjoja, joilla on myös tiedostokoko
            library.AddBook(new EBook("Mistborn", "Brandon Sanderson", 4.5));
            library.AddBook(new EBook("The Way of Kings", "Brandon Sanderson", 6.1));
            library.AddBook(new EBook("Digital Fortress", "Dan Brown", 3.2));
            library.AddBook(new EBook("Snow Crash", "Neal Stephenson", 2.8));

            // GetBooks palauttaa IReadable-rajapinnan kautta luettavia kohteita.
            // Tässä ne muunnetaan takaisin Book-tyyppisiksi, jotta saadaan käyttöön
            // teoksen otsikko, kirjailija ja saatavuustieto taulukkoa varten.
            foreach (IReadable item in library.GetBooks())
            {
                Book book = (Book)item;
                dgvBooks.Rows.Add(book.Title, book.Author, book.Availability, false);
            }
        }

        private void chkEBook_CheckedChanged(object sender, EventArgs e) // Suoritetaan, kun E-Book-valinnan tila muuttuu
        {
            // FileSize-kenttä aktivoidaan vain e-kirjoille, koska tavallisilla kirjoilla
            // ei ole tiedostokokoon liittyvää tietoa.
            txtFileSize.Enabled = chkEBook.Checked;
        }

        private void dgvBooks_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            // DataGridView ei aina vahvista checkboxin muutosta heti yhdellä klikkauksella.
            // CommitEdit pakottaa muutoksen talteen saman tien, jotta CellContentClick
            // käsittelee varmasti ajantasaisen arvon.
            if (dgvBooks.IsCurrentCellDirty)
            {
                dgvBooks.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvBooks_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Reagoidaan vain silloin, kun klikattu solu kuuluu checkbox-sarakkeeseen
            // ja rivi on oikea data-rivi.
            if (e.RowIndex >= 0 && e.ColumnIndex == 3)
            {
                bool isChecked = false; // Oletuksena checkbox tulkitaan pois päältä olevaksi

                if (dgvBooks.Rows[e.RowIndex].Cells[3].Value != null)
                {
                    // Luetaan checkboxin uusi tila ja muunnetaan se booleaniksi
                    isChecked = Convert.ToBoolean(dgvBooks.Rows[e.RowIndex].Cells[3].Value);
                }

                string currentAvailability = dgvBooks.Rows[e.RowIndex].Cells[2].Value.ToString();
                bool isEBook = currentAvailability.Contains("E-Book");
                // Tunnistetaan e-kirja saatavuustekstin perusteella.
                // Tämä toimii tässä toteutuksessa, koska Availability-teksti sisältää aina merkinnän "E-Book".

                if (isChecked)
                {
                    // Kun rivi valitaan checkboxilla, sen tila muutetaan lainatuksi.
                    // E-kirjalle säilytetään erillinen teksti, jotta tyyppi näkyy edelleen käyttöliittymässä.
                    if (isEBook)
                    {
                        dgvBooks.Rows[e.RowIndex].Cells[2].Value = "Borrowed (E-Book)";
                    }
                    else
                    {
                        dgvBooks.Rows[e.RowIndex].Cells[2].Value = "Borrowed";
                    }
                }
                else
                {
                    // Kun valinta poistetaan, kirja palautetaan saatavilla-tilaan.
                    if (isEBook)
                    {
                        dgvBooks.Rows[e.RowIndex].Cells[2].Value = "Available (E-Book)";
                    }
                    else
                    {
                        dgvBooks.Rows[e.RowIndex].Cells[2].Value = "Available";
                    }
                }

                UpdateStatistics(); // Tilastot lasketaan uudelleen aina tilamuutoksen jälkeen
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) // Suoritetaan aina, kun hakukentän sisältö muuttuu
        {
            string searchText = txtSearch.Text.Trim().ToLower();
            // Poistetaan alun ja lopun tyhjät merkit ja muutetaan teksti pieniksi kirjaimiksi,
            // jotta haku ei ole riippuvainen isoista/pienistä kirjaimista.

            foreach (DataGridViewRow row in dgvBooks.Rows)
            {
                if (row.Cells[0].Value != null && row.Cells[1].Value != null)
                {
                    string title = row.Cells[0].Value.ToString().ToLower();
                    string author = row.Cells[1].Value.ToString().ToLower();

                    // Korostus tehdään vasta, kun käyttäjä on kirjoittanut vähintään 3 merkkiä.
                    // Näin vältetään liian aikainen "meluisa" korostus lyhyillä hakusanoilla.
                    if (searchText.Length >= 3 && (title.Contains(searchText) || author.Contains(searchText)))
                    {
                        row.DefaultCellStyle.BackColor = Color.LightYellow; // Osuma korostetaan käyttäjälle näkyvästi
                    }
                    else
                    {
                        row.DefaultCellStyle.BackColor = Color.White; // Muut rivit palautetaan normaaliksi
                    }
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e) // Search-painikkeen tapahtuma
        {
            // Hyödynnetään samaa logiikkaa kuin reaaliaikaisessa haussa,
            // jotta koodia ei tarvitse kirjoittaa kahteen kertaan.
            txtSearch_TextChanged(sender, e);
        }

        private void btnAddBook_Click(object sender, EventArgs e) // Lisää kirja / e-kirja
        {
            string title = txtTitle.Text.Trim();
            string author = txtAuthor.Text.Trim();

            if (title == "" || author == "")
            {
                MessageBox.Show("Please enter title and author.");
                return; // Keskeytetään lisäys, jos pakolliset tiedot puuttuvat
            }

            if (chkEBook.Checked)
            {
                double fileSize;

                // TryParse estää ohjelmaa kaatumasta virheelliseen syötteeseen.
                // Jos käyttäjä kirjoittaa esimerkiksi tekstiä numeron sijasta,
                // metodi palauttaa false eikä poikkeusta synny.
                if (!double.TryParse(txtFileSize.Text.Trim(), out fileSize))
                {
                    MessageBox.Show("Please enter a valid file size for the E-Book.");
                    return;
                }

                EBook newEBook = new EBook(title, author, fileSize);
                library.AddBook(newEBook); // Lisätään tieto myös taustalla olevaan kirjastolistan rakenteeseen
                dgvBooks.Rows.Add(newEBook.Title, newEBook.Author, newEBook.Availability, false);
                // Lisätään sama tieto näkyviin käyttöliittymän taulukkoon
            }
            else
            {
                Book newBook = new Book(title, author);
                library.AddBook(newBook);
                dgvBooks.Rows.Add(newBook.Title, newBook.Author, newBook.Availability, false);
            }

            // Tyhjennetään syöttökentät, jotta seuraavan kirjan lisääminen on käyttäjälle nopeampaa
            txtTitle.Clear();
            txtAuthor.Clear();
            txtFileSize.Clear();
            chkEBook.Checked = false;

            UpdateStatistics();
        }

        private void btnDeleteSelected_Click(object sender, EventArgs e) // Poistaa kaikki valitut rivit
        {
            bool anySelected = false;

            // Tarkistetaan ensin, onko yksikään rivi valittuna.
            // Näin vältetään turha varmistusikkuna tilanteessa, jossa mitään poistettavaa ei ole.
            for (int i = 0; i < dgvBooks.Rows.Count; i++)
            {
                if (dgvBooks.Rows[i].Cells[3].Value != null && Convert.ToBoolean(dgvBooks.Rows[i].Cells[3].Value) == true)
                {
                    anySelected = true;
                    break;
                }
            }

            if (!anySelected)
            {
                MessageBox.Show("No books selected.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete selected book(s)?",
                "Confirm delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.No)
            {
                return; // Käyttäjä perui poistamisen
            }

            bool deletedAny = false;

            // Rivejä poistetaan lopusta alkuun, jotta indeksit eivät siirry kesken silmukan.
            // Tämä on turvallinen tapa poistaa useita rivejä samasta taulukosta.
            for (int i = dgvBooks.Rows.Count - 1; i >= 0; i--)
            {
                DataGridViewRow row = dgvBooks.Rows[i];

                if (row.Cells[3].Value != null && Convert.ToBoolean(row.Cells[3].Value) == true)
                {
                    dgvBooks.Rows.RemoveAt(i);
                    deletedAny = true;
                }
            }

            if (deletedAny)
            {
                MessageBox.Show("Selected book(s) deleted.");
                UpdateStatistics();
            }
        }

        private void UpdateStatistics() // Päivittää käyttöliittymässä näkyvät yhteenvetotiedot
        {
            int totalBooks = dgvBooks.Rows.Count; // Kokonaismäärä saadaan suoraan taulukon rivien lukumäärästä
            int availableBooks = 0;
            int borrowedBooks = 0;
            int eBooks = 0;

            foreach (DataGridViewRow row in dgvBooks.Rows)
            {
                if (row.Cells[2].Value != null)
                {
                    string availability = row.Cells[2].Value.ToString();

                    // Saatavuus päätellään tekstin alusta.
                    // Tämä toimii, koska ohjelmassa kaikki tilat on rakennettu
                    // yhtenäisessä muodossa: "Available..." tai "Borrowed".
                    if (availability.StartsWith("Available"))
                    {
                        availableBooks++;
                    }

                    if (availability.StartsWith("Borrowed"))
                    {
                        borrowedBooks++;
                    }

                    if (availability.Contains("E-Book"))
                    {
                        eBooks++;
                    }
                }
            }

            // Päivitetään labelit niin, että käyttöliittymä näyttää aina ajantasaiset luvut
            lblTotalBooks.Text = $"Total books: {totalBooks}";
            lblAvailableBooks.Text = $"Available: {availableBooks}";
            lblBorrowedBooks.Text = $"Borrowed: {borrowedBooks}";
            lblEBooks.Text = $"EBooks: {eBooks}";
        }

        private void btnSaveCatalog_Click(object sender, EventArgs e) // Tallentaa näkyvän katalogin tekstitiedostoon
        {
            dgvBooks.EndEdit();
            // Varmistetaan, että mahdollinen juuri klikattu checkbox tai muu muokattu solu
            // ehtii tallentua ennen tiedoston kirjoittamista.

            using (StreamWriter writer = new StreamWriter("catalog.txt"))
            {
                foreach (DataGridViewRow row in dgvBooks.Rows)
                {
                    // Tallennetaan vain rivit, joilla kaikki tarvittavat tiedot ovat olemassa
                    if (row.Cells[0].Value != null &&
                        row.Cells[1].Value != null &&
                        row.Cells[2].Value != null &&
                        row.Cells[3].Value != null)
                    {
                        string title = row.Cells[0].Value.ToString();
                        string author = row.Cells[1].Value.ToString();
                        string availability = row.Cells[2].Value.ToString();
                        string selected = row.Cells[3].Value.ToString();

                        // Käytetään puolipistettä erotinmerkkinä, jotta rivin tiedot voidaan myöhemmin
                        // lukea takaisin helposti Split-metodilla.
                        writer.WriteLine($"{title};{author};{availability};{selected}");
                    }
                }
            }

            MessageBox.Show("Catalog saved to catalog.txt");
        }

        private void btnLoadCatalog_Click(object sender, EventArgs e) // Lataa katalogin tekstitiedostosta takaisin ohjelmaan
        {
            if (!File.Exists("catalog.txt"))
            {
                MessageBox.Show("File not found.");
                return;
            }

            dgvBooks.Rows.Clear(); // Tyhjennetään näkyvä taulukko ennen uuden datan latausta
            library.ClearBooks(); // Tyhjennetään myös taustalla oleva tietorakenne, jotta tiedot pysyvät synkassa

            foreach (string line in File.ReadAllLines("catalog.txt"))
            {
                string[] parts = line.Split(';'); // Jaetaan yhden rivin tiedot erotinmerkin perusteella

                if (parts.Length == 4)
                {
                    bool selected = false;
                    bool.TryParse(parts[3], out selected); // Muunnetaan checkboxin tila takaisin boolean-arvoksi

                    string title = parts[0];
                    string author = parts[1];
                    string availability = parts[2];

                    if (availability.Contains("E-Book"))
                    {
                        // Tiedostosta ei tällä hetkellä tallenneta e-kirjan todellista tiedostokokoa,
                        // joten latauksessa käytetään väliaikaisesti arvoa 0.
                        EBook ebook = new EBook(title, author, 0);
                        ebook.Availability = availability;
                        library.AddBook(ebook);
                    }
                    else
                    {
                        Book book = new Book(title, author);
                        book.Availability = availability;
                        library.AddBook(book);
                    }

                    dgvBooks.Rows.Add(title, author, availability, selected);
                }
            }

            UpdateStatistics();
            MessageBox.Show("Catalog loaded.");
        }

        private void dgvBooks_CellDoubleClick(object sender, DataGridViewCellEventArgs e) // Tuplaklikkaus näyttää lisätiedon kirjasta
        {
            if (e.RowIndex >= 0 && e.RowIndex < library.GetBooks().Count)
            {
                // Haetaan klikattua riviä vastaava kirja kirjaston listasta.
                // IReadable-rajapinnan ansiosta kuvaus voidaan hakea samalla tavalla
                // riippumatta siitä, onko kyseessä tavallinen kirja vai e-kirja..
                IReadable readable = library.GetBooks()[e.RowIndex];
                MessageBox.Show(readable.GetDescription(), "Book Info");
            }
        }
    }
}
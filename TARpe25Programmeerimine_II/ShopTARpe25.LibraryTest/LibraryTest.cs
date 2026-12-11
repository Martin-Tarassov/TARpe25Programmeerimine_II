using Microsoft.Extensions.DependencyInjection;
using ShopTARpe25.Core.Dto;
using ShopTARpe25.Core.ServiceInterface;

namespace ShopTARpe25.LibraryTest
{
    // Iga test loob ise oma testandmed ning käivitub eraldatud andmebaasis (vt TestBase).
    // Testid ei sõltu käivitamise järjekorrast ega jagatud olekust.
    public class LibraryTest : TestBase
    {
        // X1: Raamatu lisamine — uus raamat salvestub ja selle IsAvailable on true
        [Fact]
        public async Task Should_AddBook_WhenIsAvailableIsTrue()
        {
            // arrange
            BookDto dto = MockBookA();

            // act
            var create = await Svc<IBookServices>().Create(dto);
            var detail = await Svc<IBookServices>().DetailsAsync(create.Id);

            // assert
            Assert.NotNull(create);
            Assert.NotNull(detail);
            Assert.Equal(create.Id, detail.Id);
            Assert.Equal(dto.Title, detail.Title);
            Assert.Equal(dto.Author, detail.Author);
            Assert.Equal(dto.PublishedYear, detail.PublishedYear);
            Assert.True(detail.IsAvailable);
        }

        // X2: Päring ilmumisaasta järgi — aastaga 2020 leitakse A ja C, kuid mitte B
        [Fact]
        public async Task Should_GetBooksByYear_WhenYearIs2020()
        {
            // arrange
            var bookA = await Svc<IBookServices>().Create(MockBookA());
            var bookB = await Svc<IBookServices>().Create(MockBookB());
            var bookC = await Svc<IBookServices>().Create(MockBookC());

            // act
            var result = await Svc<IBookServices>().GetByYear(2020);

            // assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.Contains(result, x => x.Id == bookA.Id);
            Assert.Contains(result, x => x.Id == bookC.Id);
            Assert.DoesNotContain(result, x => x.Id == bookB.Id);
        }

        // X3: Päring pealkirja järgi — "Andmebaaside alused" tagastab õige raamatu; puuduv pealkiri tagastab kokkulepitud tühja/puuduva tulemuse
        [Fact]
        public async Task Should_GetBookByTitle_WhenTitleExistsOrMissing()
        {
            // arrange
            await Svc<IBookServices>().Create(MockBookA());
            var bookB = await Svc<IBookServices>().Create(MockBookB());
            await Svc<IBookServices>().Create(MockBookC());

            // act
            var found = await Svc<IBookServices>().GetByTitle("Andmebaaside alused");
            var missing = await Svc<IBookServices>().GetByTitle("Sellist raamatut pole");

            // assert
            Assert.NotNull(found);
            Assert.Equal(bookB.Id, found.Id);
            Assert.Equal("Andmebaaside alused", found.Title);
            Assert.Null(missing);
        }

        // X4: Aktiivsed laenutused — leitakse laenutus, mille ReturnDate puudub; tagastatud laenutus ei kuulu aktiivsete hulka
        // NB! Kui teenuses puudub eraldi meetod aktiivsete laenutuste jaoks, testime olemasolevate laenutusmeetodite kaudu.
        [Fact]
        public async Task Should_FindActiveLoan_WhenReturnDateIsNull()
        {
            // arrange
            var bookB = await Svc<IBookServices>().Create(MockBookB());
            var bookC = await Svc<IBookServices>().Create(MockBookC());
            var readerA = await Svc<IBookServices>().CreateReader(MockReaderA());

            await Svc<IBookServices>().BorrowBook(bookB.Id, readerA.Id);
            await Svc<IBookServices>().BorrowBook(bookC.Id, readerA.Id);
            await Svc<IBookServices>().ReturnBook(bookC.Id);

            // act
            var loans = await Svc<IBookServices>().GetLoansByReader(readerA.Id);
            var borrowed = await Svc<IBookServices>().GetBorrowed();

            var activeLoan = loans.SingleOrDefault(x => x.BookId == bookB.Id);
            var returnedLoan = loans.SingleOrDefault(x => x.BookId == bookC.Id);

            // assert
            Assert.Equal(2, loans.Count);
            Assert.NotNull(activeLoan);
            Assert.Null(activeLoan.ReturnDate);
            Assert.NotNull(returnedLoan);
            Assert.NotNull(returnedLoan.ReturnDate);
            Assert.Single(borrowed);
            Assert.Equal(bookB.Id, borrowed[0].Id);
        }

        // X5: Pealkirja muutmine — pärast meetodi käivitamist on raamatu uus pealkiri säilinud
        [Fact]
        public async Task Should_SaveNewTitle_WhenUpdateBook()
        {
            // arrange
            var create = await Svc<IBookServices>().Create(MockBookA());
            string previousTitle = create.Title;

            BookDto updateDto = MockBookA();
            updateDto.Id = create.Id;
            updateDto.Title = "Uus pealkiri";

            // act
            await Svc<IBookServices>().Update(updateDto);

            // assert
            using var scope = ServiceProvider.CreateScope();
            var detail = await scope.ServiceProvider
                .GetRequiredService<IBookServices>()
                .DetailsAsync(create.Id);

            Assert.NotNull(detail);
            Assert.Equal(create.Id, detail.Id);
            Assert.Equal("Uus pealkiri", detail.Title);
            Assert.NotEqual(previousTitle, detail.Title);
        }

        // X6: Tagastamine — ReturnDate määratakse ja raamatu IsAvailable muutub true-ks
        [Fact]
        public async Task Should_SetReturnDateAndIsAvailable_WhenReturnBook()
        {
            // arrange
            var bookB = await Svc<IBookServices>().Create(MockBookB());
            var readerA = await Svc<IBookServices>().CreateReader(MockReaderA());
            await Svc<IBookServices>().BorrowBook(bookB.Id, readerA.Id);

            // act
            var result = await Svc<IBookServices>().ReturnBook(bookB.Id);

            // assert
            using var scope = ServiceProvider.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IBookServices>();

            var loans = await service.GetLoansByReader(readerA.Id);
            var detail = await service.DetailsAsync(bookB.Id);

            Assert.NotNull(result);
            Assert.Single(loans);
            Assert.NotNull(loans[0].ReturnDate);
            Assert.NotNull(detail);
            Assert.True(detail.IsAvailable);
        }

        // X7: Lugeja lisamine — lugeja salvestub ja on päringuga leitav
        [Fact]
        public async Task Should_AddReader_WhenReaderIsFoundByQuery()
        {
            // arrange
            ReaderDto dto = MockReaderA();

            // act
            var create = await Svc<IBookServices>().CreateReader(dto);
            var readers = await Svc<IBookServices>().GetAllReaders();

            // assert
            Assert.NotNull(create);
            Assert.Single(readers);
            Assert.Equal(create.Id, readers[0].Id);
            Assert.Equal(dto.FullName, readers[0].FullName);
            Assert.Equal(dto.Email, readers[0].Email);
        }

        // X8: Kustutamine — aktiivse laenutusega raamatut ei kustutata, seoseta raamatut saab kustutada
        // NB! InMemory ei jõusta kõiki võõrvõtme-/kustutusreegleid nagu relatsiooniline DB,
        // seega kontrollime rakenduse enda reeglit Delete meetodi käitumise kaudu.
        [Fact]
        public async Task Should_NotDeleteBookWithActiveLoan_AndDeleteBookWithoutLoan()
        {
            // arrange
            var bookA = await Svc<IBookServices>().Create(MockBookA());
            var bookB = await Svc<IBookServices>().Create(MockBookB());
            var readerA = await Svc<IBookServices>().CreateReader(MockReaderA());
            await Svc<IBookServices>().BorrowBook(bookB.Id, readerA.Id);

            // act
            var rejected = await Svc<IBookServices>().Delete(bookB.Id);
            var deleted = await Svc<IBookServices>().Delete(bookA.Id);

            // assert
            var detailA = await Svc<IBookServices>().DetailsAsync(bookA.Id);
            var detailB = await Svc<IBookServices>().DetailsAsync(bookB.Id);

            Assert.Null(rejected);
            Assert.NotNull(detailB);
            Assert.Equal(bookB.Id, detailB.Id);

            Assert.NotNull(deleted);
            Assert.Equal(bookA.Id, deleted.Id);
            Assert.Null(detailA);
        }

        private BookDto MockBookA()
        {
            return new BookDto
            {
                Title = "Tarkvara testimine",
                Author = "Mari Tamm",
                PublishedYear = 2020
            };
        }

        private BookDto MockBookB()
        {
            return new BookDto
            {
                Title = "Andmebaaside alused",
                Author = "Jaan Kask",
                PublishedYear = 2010
            };
        }

        private BookDto MockBookC()
        {
            return new BookDto
            {
                Title = "Veebirakendused",
                Author = "Liis Saar",
                PublishedYear = 2020
            };
        }

        private ReaderDto MockReaderA()
        {
            return new ReaderDto
            {
                FullName = "Kati Kask",
                Email = "kati.kask@example.test"
            };
        }
    }
}
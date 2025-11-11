namespace Ketabe.Controllers;

public class BooksController : Controller
{
    private readonly Database _context;
    private readonly UserManager<User> _userManager;
    private readonly IWebHostEnvironment _hostingEnvironment;

    public BooksController(Database context, UserManager<User> userManager, IWebHostEnvironment hostingEnvironment)
    {
        _context = context;
        _userManager = userManager;
        _hostingEnvironment = hostingEnvironment;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        var books = await _context.Books
            .Include(b => b.Author)
            .ThenInclude(a => a.User)
            .Include(b => b.Category)
            .ToListAsync();

        return View(books);
    }

    [HttpGet]
    //[Authorize(Roles = RoleConstants.Author)]
    public IActionResult Create()
    {
        ViewBag.Categories = _context.Categories.ToList();
        return View(new BookCreationDto());
    }

    [HttpPost]
    //[Authorize(Roles = RoleConstants.Author)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromForm] BookCreationDto bookDto, IFormFile? coverImage)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = _context.Categories.ToList();
            return View(bookDto);
        }

        var userId = "admin-id-123";
        if (userId == null) return Unauthorized();

        string? imagePath = PathConstants.DefaultBookCoverUrl;
        if (coverImage != null)
        {
            imagePath = await SaveImageLocally(coverImage);
        }

        var book = new Book
        {
            Title = bookDto.Title,
            Description = bookDto.Description,
            PublishedDate = bookDto.PublishedDate,
            CategoryId = bookDto.CategoryId,
            CoverImageUrl = imagePath,
            AuthorId = userId,
            IsDeleted = false
        };

        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Roles = RoleConstants.Author)]
    public async Task<IActionResult> Edit(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null || book.IsDeleted) return NotFound();

        var userId = _userManager.GetUserId(User);
        if (book.AuthorId != userId)
        {
            return Forbid();
        }

        ViewBag.Categories = _context.Categories.ToList();
        ViewBag.BookId = book.Id;

        var bookDto = new BookUpdateDto
        {
            Title = book.Title,
            Description = book.Description,
            CategoryId = book.CategoryId
        };

        return View(bookDto);
    }

    [HttpPost]
    [Authorize(Roles = RoleConstants.Author)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, BookUpdateDto bookDto)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = _context.Categories.ToList();
            return View(bookDto);
        }

        var book = await _context.Books.FindAsync(id);
        if (book == null || book.IsDeleted) return NotFound();

        var userId = _userManager.GetUserId(User);
        if (book.AuthorId != userId) return Forbid();

        book.Title = bookDto.Title;
        book.Description = bookDto.Description;
        book.CategoryId = bookDto.CategoryId;

        try
        {
            _context.Update(book);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException) when (!BookExists(id))
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = RoleConstants.Author)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var book = await _context.Books
                                 .FirstOrDefaultAsync(b => b.Id == id);

        if (book == null || book.IsDeleted) return NotFound();

        var userId = _userManager.GetUserId(User);
        if (book.AuthorId != userId) return Forbid();

        // تنفيذ الحذف الناعم (Soft Delete)
        book.IsDeleted = true;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Roles = RoleConstants.Author)]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _context.Books.FindAsync(id);

        if (book == null || book.IsDeleted) return NotFound();

        var userId = _userManager.GetUserId(User);
        if (book.AuthorId != userId) return Forbid();

        return View(book);
    }


    private bool BookExists(int id)
    {
        return _context.Books.Any(e => e.Id == id && !e.IsDeleted);
    }

    private async Task<string> SaveImageLocally(IFormFile image)
    {
        var uploadsFolder = Path.Combine(
            _hostingEnvironment.WebRootPath,
            PathConstants.BookCoverFolder
        );

        if (!Directory.Exists(uploadsFolder))
        {
            Directory.CreateDirectory(uploadsFolder);
        }

        var uniqueFileName = Guid.NewGuid().ToString() + "_" + image.FileName;
        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

        using (var fileStream = new FileStream(filePath, FileMode.Create))
        {
            await image.CopyToAsync(fileStream);
        }

        return $"/{PathConstants.BookCoverFolder}/{uniqueFileName}";
    }
}
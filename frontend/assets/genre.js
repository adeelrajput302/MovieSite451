document.addEventListener("DOMContentLoaded", () => {
    const genres = [
        "Action",
        "Action & Adventure",
        "Adventure",
        "Animation",
        "Biography",
        "Bold",
        "Comedy",
        "Cookery",
        "Crime",
        "Documentary",
        "Drama",
        "Erotic",
        "Family",
        "Fantasy",
        "History",
        "Horror",
        "Kids",
        "Music",
        "Mystery",
        "Reality",
        "Romance",
        "Sci-Fi & Fantasy",
        "Science Fiction",
        "Sports",
        "Talk",
        "Thriller",
        "War",
        "War & Politics",
        "Western"
    ];

    const genreList = document.getElementById("genreList");

    genres.forEach(genre => {
        // Create a URL-friendly slug from genre name
        const slug = genre.toLowerCase()
            .replace(/&/g, 'and')     // Replace & with 'and'
            .replace(/[^a-z0-9]+/g, '-') // Replace spaces and non-alphanumerics with hyphens
            .replace(/(^-|-$)/g, '');  // Remove starting or ending hyphens

        const li = document.createElement("li");
        li.innerHTML = `<a href="/genres/${slug}.html" class="block bg-white p-4 rounded shadow hover:bg-blue-50">${genre}</a>`;
        genreList.appendChild(li);
    });
});

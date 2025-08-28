document.addEventListener('DOMContentLoaded', async () => {
    const urlParams = new URLSearchParams(window.location.search);
    const id = urlParams.get('id');

    if (!id) {
        document.getElementById('movie-details').innerHTML = '<p class="text-red-500">No movie ID provided.</p>';
        return;
    }

    try {
        const response = await fetch(`http://localhost:5118/api/movies/${id}`);
        if (!response.ok) throw new Error('Failed to fetch movie');
        const movie = await response.json();
        document.getElementById('movie-details').innerHTML = `
            <div class="bg-white p-4 rounded shadow">
                <img src="${movie.posterUrl}" alt="${movie.title}" class="w-full h-64 object-cover rounded">
                <h2 class="text-2xl font-semibold">${movie.title}</h2>
                <p>${movie.description}</p>
                <p>Year: ${movie.year}</p>
                <p>IMDb: ${movie.imdbRating}</p>
                <p>Category: ${movie.category.name}</p>
                <p>Genre: ${movie.genre.name}</p>
                <a href="${movie.downloadLink}" class="text-blue-600 hover:underline">Download</a>
            </div>
        `;
    } catch (error) {
        console.error('Error loading movie:', error);
        document.getElementById('movie-details').innerHTML = '<p class="text-red-500">Error loading movie</p>';
    }
});

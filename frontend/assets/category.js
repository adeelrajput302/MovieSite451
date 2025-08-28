document.addEventListener("DOMContentLoaded", () => {
    const categories = [
        "TV Web Series",
        "Assamese Movies",
        "Bengali Movies",
        "Gujarati Movies",
        "Punjabi Movies",
        "Bhojpuri Movies",
        "Marathi Movies",
        "Nepali Movies",
        "Odia Movies",
        "Pakistani/Others",
        "Hollywood English Movies",
        "South Indian Hindi"
    ];

    const categoryList = document.getElementById("categoryList");

    categories.forEach(category => {
        const li = document.createElement("li");
        li.innerHTML = `<a href="#" class="block bg-white p-4 rounded shadow hover:bg-blue-50">${category}</a>`;
        categoryList.appendChild(li);
    });
});

let debounceTimer;

function debouncedSearch() {
    clearTimeout(debounceTimer);
    debounceTimer = setTimeout(() => {
        document.getElementById("filterForm").submit();
    }, 500); // Delay in ms
}
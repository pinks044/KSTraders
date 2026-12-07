
function filterSidebar(query) {
    query = query.toLowerCase().trim();

    document.querySelectorAll('#sidebarMenu > li').forEach(cat => {
        const mainLink = cat.querySelector(':scope > a.nav-link');
        const submenu = cat.querySelector('ul.collapse');
        let matchFound = false;

        if (query === '') {
            cat.style.display = '';
            if (submenu) {
                const isActiveSection = !!submenu.querySelector('.nav-link.active');
                submenu.classList.toggle('show', isActiveSection);
                mainLink.setAttribute('aria-expanded', String(isActiveSection));
                submenu.querySelectorAll('li').forEach(item => {
                    item.style.display = '';
                });
            }
            return;
        }

        if (mainLink && mainLink.textContent.toLowerCase().includes(query)) {
            matchFound = true;
        }

        if (submenu) {
            const submenuItems = submenu.querySelectorAll('a.nav-link');
            let submenuMatch = false;

            submenuItems.forEach(item => {
                if (item.textContent.toLowerCase().includes(query)) {
                    item.closest('li').style.display = '';
                    submenuMatch = true;
                } else {
                    item.closest('li').style.display = 'none';
                }
            });

            if (submenuMatch) {
                submenu.classList.add('show');
                mainLink.setAttribute('aria-expanded', 'true');
                matchFound = true;
            } else {
                submenu.classList.remove('show');
                mainLink.setAttribute('aria-expanded', 'false');
            }
        }

        cat.style.display = matchFound ? '' : 'none';
    });
}

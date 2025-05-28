// buyer-status-toggle.js

async function toggleStatus(buyerId, newStatus) {
    const tokenElem = document.getElementById("RequestVerificationToken");
    const token = tokenElem ? tokenElem.value : '';

    try {
        const response = await fetch('/Buyer/ToggleStatus', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': token
            },
            body: JSON.stringify({ id: buyerId, isActive: newStatus })
        });

        if (!response.ok) throw new Error('Status update failed.');

        const result = await response.json();
        console.log(`Status updated: BuyerId=${buyerId}, Active=${newStatus}`);
        // Optional: Update UI here to reflect new status
    } catch (error) {
        console.error("Error:", error);
        alert("Error updating status. Please try again.");
    }
}


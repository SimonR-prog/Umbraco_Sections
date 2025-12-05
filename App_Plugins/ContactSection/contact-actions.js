

export async function fetchAllContactRequests() {
    try {
        const response = await fetch("/umbraco/api/contact/")

        if (!response.ok) {
            throw new Error("Could not fetch the contact requests.")
        }
        console.log("Successfully fetched the list of contact requests.")

        return await response.json();
    }
    catch (error) {
        console.error(error);
    }
}

export async function fetchAContactRequest(id) {
    try {
        const response = await fetch(`/umbraco/api/contact/${id}`)
        if (!response.ok) {
            throw new Error("Could not fetch the contact.")
        }
        console.log("Successfully fetched the single contact.")
        return await response.json();
    }
    catch (error) {
        console.error(error)
    }
}

export async function deleteContactRequest(id) {
    try {
        const response = await fetch(`/umbraco/api/contact/${id}`, {
            method: "DELETE"
        });
        if (!response.ok) {
            throw new Error("Could not deleted the contact.")
        }
        console.log("Successfully deleted the contact.")
        return;
    }
    catch (error) {
        console.error(error)
    }
}

export async function sendResponse(id, responseText) {
    try {
        const responseMessage = {
            Id: id,
            Message: responseText
        }

        const response = await fetch(`/umbraco/api/contact/respond`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(responseMessage)
        })
        if (!response.ok) {
            throw new Error("Could not send the response.")
        }
        console.log("Successfully sent the response.")
        return;
    }
    catch (error) {
        console.error(error)
    }
}
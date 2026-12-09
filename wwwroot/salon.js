window.salon = {
    async request(path, method, body) {
        const headers = { Accept: "application/json" };
        if (method !== "GET") {
            headers["X-CSRF-TOKEN"] = document.querySelector('input[name="__RequestVerificationToken"]').value;
        }
        if (body !== null) headers["Content-Type"] = "application/json";
        const response = await fetch("/api/" + path, {
            method, headers, body: body === null ? undefined : JSON.stringify(body)
        });
        if (!response.ok) {
            if (response.status === 401) throw new Error("Please sign in again.");
            if (response.status === 403) throw new Error("You do not have access to this page.");
            const message = await response.text();
            if (response.headers.get("content-type")?.includes("json")) {
                const problem = JSON.parse(message);
                throw new Error(typeof problem === "string" ? problem :
                    Object.values(problem.errors || {}).flat()[0] || "Please check your details.");
            }
            throw new Error(message && message.length < 200 ? message : "Unable to save. Please try again.");
        }
        return response.status === 204 ? null : response.json();
    }
};

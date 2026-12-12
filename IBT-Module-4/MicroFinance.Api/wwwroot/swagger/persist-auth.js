
(function () {
    const storageKey = "microfinance-swagger-token";

    function restoreToken() {
        const token = localStorage.getItem(storageKey);

        if (!token) {
            return;
        }

        const authData = JSON.parse(token);

        if (authData.expiresAt && Date.now() >= authData.expiresAt) {
            localStorage.removeItem(storageKey);
            return;
        }

        if (window.ui) {
            window.ui.preauthorizeApiKey("Bearer", authData.token);
        }
    }

    function saveToken() {
        if (!window.ui) {
            return;
        }

        const auth = window.ui.getState().get("auth");

        if (!auth) {
            return;
        }

        const authorized = auth.get("authorized");

        if (!authorized) {
            return;
        }

        const bearer = authorized.get("Bearer");

        if (!bearer) {
            return;
        }

        const token = bearer.getIn(["value", "token"]);

        if (token) {
            const parts = token.split(".");
            const payload = JSON.parse(atob(
                parts[1].replace(/-/g, "+").replace(/_/g, "/")
            ));

            localStorage.setItem(storageKey, JSON.stringify({
                token: token,
                expiresAt: payload.exp * 1000
            }));
        }
    }

    window.addEventListener("load", function () {
        const interval = setInterval(function () {
            if (window.ui) {
                clearInterval(interval);
                restoreToken();

                window.ui.getSystem().authActions.authorize = 
                    window.ui.getSystem().authActions.authorize;

                window.addEventListener("beforeunload", saveToken);
            }
        }, 300);
    });
})();

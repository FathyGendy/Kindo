(function () {
    "use strict";

    if (typeof window === 'undefined') return;

    if (typeof window.signalR === 'undefined') {
        window.connectionStartPromise = window.connectionStartPromise || Promise.resolve();
        return;
    }

    if (typeof window.connection !== 'undefined' && window.connection && typeof window.connection.start === 'function') {
        if (typeof window.connectionStartPromise === 'undefined') {
            window.connectionStartPromise = window.connection.start().catch(() => { });
        }
        return;
    }

    var connection = new signalR.HubConnectionBuilder()
        .withUrl("/chatHub")
        .withAutomaticReconnect()
        .build();

    var connectionStartPromise = connection.start()
        .catch(err => {
            console.error('ChatHub connection failed', err);
        });

    window.connection = connection;
    window.connectionStartPromise = connectionStartPromise;
})();

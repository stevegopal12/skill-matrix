window.LocalStorageFunction = {
    getItem: function (name) {
        return localStorage.getItem(name);
    },
    setItem: function (name, value) {
        localStorage.setItem(name, value);
    }
}
window.reloadOnce = function () {
    const pathKey = "reloaded_" + window.location.pathname; 

    if (!sessionStorage.getItem(pathKey)) {
        sessionStorage.setItem(pathKey, "true");
        const fullUrl = window.location.origin + window.location.pathname + window.location.search;
        window.location.href = fullUrl;
    } else {
        sessionStorage.removeItem(pathKey);
    }
}

function navigateToWebsite(url) {
    let currentUrl = window.location.hostname;
    let protocol = window.location.protocol;
    let port = window.location.port;

    let path = protocol + "//" + currentUrl + (port ? ":" + port : "") + url;

    console.log(path);
    window.location.href = path;
}

//function navigateToWebsite(url) {
//    let currentUrl = window.location.hostname;
//    let protocol = window.location.protocol;
//    var path = protocol + "//" + currentUrl + url;
//    console.log(path);
//    window.location.href = path;
//}

window.preventNavigation = function () {
    window.addEventListener("beforeunload", function (event) {
        console.log(window.location.href)
        event.preventDefault();
        event.returnValue = "You have unsaved changes. Do you really want to leave?";
    });
};
window.getAntiforgeryToken = function () {
    const tokenElement = document.querySelector('input[name="__RequestVerificationToken"]');
    return tokenElement ? tokenElement.value : '';
};
window.allowNavigation = function () {
    window.removeEventListener("beforeunload", function () { });
};
function submitLogoutForm() {
    var form = document.getElementById('logoutForm');
    if (form) {
        form.submit();
    }
}

function disableCopyPasteById(elementId) {
    setTimeout(() => {
        const element = document.getElementById(elementId);
        if (element) {
            element.addEventListener('copy', (e) => {
                e.preventDefault();
            });

            element.addEventListener('paste', (e) => {
                e.preventDefault();
            });

            element.addEventListener('cut', (e) => {
                e.preventDefault();
            });
        } else {
            console.error("No element found with ID:", elementId);
        }
    }, 300);
}

function initDotNetObject(dotnetObjectReference) {
    if (!dotnetObjectReference) {
        return;
    }

    window.dotNetObject = dotnetObjectReference;
}
function initDotNetObjectWithKey(key, dotnetObjectReference) {
    if (!window.dotNetObjects) {
        window.dotNetObjects = {};
    }
    window.dotNetObjects[key] = dotnetObjectReference;
}
function windowResize()
{
    let heightBuffer = 90;
    let newHeight = $(window).height() - ($("header").height() + heightBuffer);
    $(`.MainContainer`).height(newHeight);
    $(window).resize(function () {
        var newHeight = $(window).height() - ($("header").height() + heightBuffer);
        $(`.MainContainer`).height(newHeight);
    });
}
function setCache(key, value) {
    localStorage.setItem(key, JSON.stringify(value));
}

function getCache(key) {
    const cachedData = localStorage.getItem(key);
    return cachedData ? JSON.parse(cachedData) : null;
}

function removeCache(key) {
    localStorage.removeItem(key);
}
function HiddenLoading() {
    const elementLoadingBar = document.getElementById('loadingBar');
    var intervalTickLoading = setInterval(() => {
        var getLoadingBarWidth = Number((elementLoadingBar.style.width).replace("%", ""));
        console.log("getLoadingBarWidth :: ", getLoadingBarWidth)
        getLoadingBarWidth += 5;
        elementLoadingBar.setAttribute('aria-valuenow', getLoadingBarWidth);
        elementLoadingBar.style.width = getLoadingBarWidth + "%";
        if (getLoadingBarWidth > 100) {
            document.getElementById('loading').style.display = 'none';
            clearInterval(intervalTickLoading);
        }
    }, 80);
}
(() => {
    function delay(milliseconds) {
        return new Promise(resolve => {
            setTimeout(resolve, milliseconds)
        });
    }
    HiddenLoading();
    Blazor.start().then(async () => {
        while (Blazor.defaultReconnectionHandler === undefined) {
            await delay(100)
        }
   
        Blazor.defaultReconnectionHandler._reconnectionDisplay = {
            show: () => { console.log("reconnection :: Up, up, and away!"); },
            update: (d) => { console.log("reconnection :: update, update, and away!"); },
            rejected: (d) => document.location.reload(),
            hide: (d) => document.location.reload(),
            failed: (d) => document.location.reload(),
        };
    });

    windowResize();
})();


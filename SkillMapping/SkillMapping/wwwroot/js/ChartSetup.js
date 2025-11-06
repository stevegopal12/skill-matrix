window.setup = (id, config) => {
    var ctx = document.getElementById(id).getContext('2d');
    if (config.options?.scales?.r?.ticks?.callback &&
        typeof config.options.scales.r.ticks.callback === "string") {
        let fn = new Function("value", config.options.scales.r.ticks.callback.replace(/^function\s*\(\w+\)\s*{/, "").slice(0, -1));
        config.options.scales.r.ticks.callback = fn;
    }
    if (config.options?.plugins?.tooltip?.callbacks?.label &&
        typeof config.options.plugins.tooltip.callbacks.label === "string") {
        let fn = new Function("context", config.options.plugins.tooltip.callbacks.label.replace(/^function\s*\(\w+\)\s*{/, "").slice(0, -1));
        config.options.plugins.tooltip.callbacks.label = fn;
    }
    new Chart(ctx, config);
}
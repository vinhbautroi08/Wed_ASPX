/* File: Content/js/dashboard.js - vẽ biểu đồ Chart.js từ window.EDU_CHARTS (do server tạo) */
(function () {
    var charts = window.EDU_CHARTS || [];
    if (!window.Chart || !charts.length) return;

    var palette = ['#2563EB', '#16A34A', '#F59E0B', '#DC2626', '#7C3AED', '#0891B2', '#DB2777', '#65A30D'];

    charts.forEach(function (c) {
        var canvas = document.getElementById(c.Id);
        if (!canvas) return;

        var isPie = c.Type === 'doughnut';
        var datasets = c.Datasets.map(function (d, i) {
            var color = palette[i % palette.length];
            return {
                label: d.Label,
                data: d.Data,
                backgroundColor: isPie ? palette : color,
                borderColor: isPie ? '#ffffff' : color,
                borderWidth: c.Type === 'line' ? 2 : (isPie ? 2 : 0),
                tension: 0.3,
                fill: false,
                borderRadius: c.Type === 'bar' ? 6 : 0
            };
        });

        var options = {
            responsive: true,
            maintainAspectRatio: false,
            plugins: { legend: { display: isPie || datasets.length > 1, position: 'bottom' } }
        };

        if (!isPie) {
            var valueAxis = { beginAtZero: true, ticks: { precision: 0 } };
            if (c.Percent) valueAxis.max = 100;
            if (c.Horizontal) {
                options.indexAxis = 'y';
                options.scales = { x: valueAxis };
            } else {
                options.scales = { y: valueAxis };
            }
        }

        new Chart(canvas, {
            type: c.Type,
            data: { labels: c.Labels, datasets: datasets },
            options: options
        });
    });
})();

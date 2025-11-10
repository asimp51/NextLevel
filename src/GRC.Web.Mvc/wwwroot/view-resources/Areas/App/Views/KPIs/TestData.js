/**
 * TestData.js
 * Sample test data for KPI Dashboard V2
 * Use this for testing and development before integrating real KPI data
 */

var KPITestData = (function () {
    'use strict';

    /**
     * Sample Line Chart Data
     */
    var lineChartData = {
        kpiName: 'Sales Revenue',
        description: 'Monthly sales revenue with targets',
        metric: '$',
        categories: ['Jan 2024', 'Feb 2024', 'Mar 2024', 'Apr 2024', 'May 2024', 'Jun 2024',
                     'Jul 2024', 'Aug 2024', 'Sep 2024', 'Oct 2024', 'Nov 2024', 'Dec 2024'],
        series: [{
            name: 'Actual',
            data: [15000, 18000, 22000, 19000, 25000, 28000, 26000, 30000, 32000, 29000, 35000, 38000],
            color: '#3B82F6',
            type: 'line'
        }],
        targetValue: 25000,
        averageValue: 26417,
        showTarget: true,
        showAverage: true,
        yAxisMin: 0,
        yAxisMax: 45000,
        enableDrilldown: true,
        drilldownSeries: []
    };

    /**
     * Sample Column Chart Data
     */
    var columnChartData = {
        kpiName: 'Customer Satisfaction Score',
        description: 'Quarterly customer satisfaction ratings',
        metric: '%',
        categories: ['Q1 2024', 'Q2 2024', 'Q3 2024', 'Q4 2024'],
        series: [{
            name: 'Score',
            data: [82, 88, 91, 95],
            color: '#22C55E',
            type: 'column'
        }],
        targetValue: 90,
        showTarget: true,
        showAverage: false,
        showDataLabels: true,
        yAxisMin: 0,
        yAxisMax: 100,
        enableDrilldown: false
    };

    /**
     * Sample Gauge Data
     */
    var gaugeData = {
        kpiName: 'Project Completion Rate',
        description: 'Current project completion percentage',
        currentValue: 78,
        targetValue: 100,
        maxValue: 100,
        metric: '%'
    };

    /**
     * Sample Comparison Chart Data (2 KPIs)
     */
    var comparisonChartData = {
        kpiName: 'Sales vs Target Comparison',
        description: 'Actual sales compared with targets',
        metric: '$',
        categories: ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun'],
        series: [{
            name: 'Actual Sales',
            data: [15000, 18000, 22000, 19000, 25000, 28000],
            color: '#3B82F6',
            type: 'column',
            yAxis: 0
        }, {
            name: 'Target',
            data: [20000, 20000, 20000, 20000, 25000, 25000],
            color: '#22C55E',
            type: 'line',
            yAxis: 0,
            dashStyle: 'ShortDash'
        }],
        showTarget: false,
        showAverage: false,
        yAxisMin: 0,
        yAxisMax: 35000
    };

    /**
     * Sample Area Chart Data
     */
    var areaChartData = {
        kpiName: 'Website Traffic',
        description: 'Daily website visitors',
        metric: 'visitors',
        categories: ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'],
        series: [{
            name: 'Visitors',
            data: [1200, 1500, 1800, 1600, 2000, 1400, 1100],
            color: '#8B5CF6',
            type: 'area'
        }],
        targetValue: 1500,
        averageValue: 1514,
        showTarget: true,
        showAverage: true,
        yAxisMin: 0,
        yAxisMax: 2500
    };

    /**
     * Sample Pie Chart Data
     */
    var pieChartData = {
        kpiName: 'Sales by Region',
        description: 'Distribution of sales across regions',
        metric: '$',
        pieData: [
            { name: 'North America', y: 45000, color: '#3B82F6' },
            { name: 'Europe', y: 32000, color: '#22C55E' },
            { name: 'Asia Pacific', y: 28000, color: '#F59E0B' },
            { name: 'Latin America', y: 15000, color: '#EF4444' },
            { name: 'Middle East', y: 12000, color: '#8B5CF6' }
        ]
    };

    /**
     * Sample Drill-down Data (Year â†’ Quarter â†’ Month)
     */
    var drilldownData = {
        year: {
            kpiName: 'Annual Sales',
            metric: '$',
            categories: ['2022', '2023', '2024'],
            series: [{
                name: 'Sales',
                data: [
                    { y: 280000, drilldown: '2022' },
                    { y: 320000, drilldown: '2023' },
                    { y: 365000, drilldown: '2024' }
                ],
                color: '#3B82F6'
            }],
            drilldownSeries: [
                {
                    id: '2022',
                    name: '2022 Quarters',
                    data: [
                        ['Q1 2022', 65000],
                        ['Q2 2022', 70000],
                        ['Q3 2022', 72000],
                        ['Q4 2022', 73000]
                    ]
                },
                {
                    id: '2023',
                    name: '2023 Quarters',
                    data: [
                        ['Q1 2023', 75000],
                        ['Q2 2023', 80000],
                        ['Q3 2023', 82000],
                        ['Q4 2023', 83000]
                    ]
                },
                {
                    id: '2024',
                    name: '2024 Quarters',
                    data: [
                        ['Q1 2024', 85000],
                        ['Q2 2024', 90000],
                        ['Q3 2024', 95000],
                        ['Q4 2024', 95000]
                    ]
                }
            ]
        }
    };

    /**
     * Multiple Gauge Samples
     */
    var gaugeDataSamples = {
        projectCompletion: {
            kpiName: 'Project Completion',
            currentValue: 78,
            targetValue: 100,
            maxValue: 100,
            metric: '%'
        },
        customerSatisfaction: {
            kpiName: 'Customer Satisfaction',
            currentValue: 92,
            targetValue: 90,
            maxValue: 100,
            metric: '%'
        },
        employeeEngagement: {
            kpiName: 'Employee Engagement',
            currentValue: 85,
            targetValue: 85,
            maxValue: 100,
            metric: '%'
        },
        qualityScore: {
            kpiName: 'Quality Score',
            currentValue: 94,
            targetValue: 95,
            maxValue: 100,
            metric: '%'
        }
    };

    /**
     * Time Series Data with Different Frequencies
     */
    var timeSeriesData = {
        daily: {
            kpiName: 'Daily Sales',
            metric: '$',
            categories: ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'],
            series: [{
                name: 'Sales',
                data: [1200, 1500, 1400, 1800, 2000, 900, 700],
                color: '#3B82F6'
            }]
        },
        weekly: {
            kpiName: 'Weekly Sales',
            metric: '$',
            categories: ['Week 1', 'Week 2', 'Week 3', 'Week 4'],
            series: [{
                name: 'Sales',
                data: [8500, 9200, 9800, 10500],
                color: '#3B82F6'
            }]
        },
        monthly: {
            kpiName: 'Monthly Sales',
            metric: '$',
            categories: ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'],
            series: [{
                name: 'Sales',
                data: [35000, 38000, 42000, 39000, 45000, 48000, 46000, 50000, 52000, 49000, 55000, 58000],
                color: '#3B82F6'
            }]
        },
        quarterly: {
            kpiName: 'Quarterly Sales',
            metric: '$',
            categories: ['Q1', 'Q2', 'Q3', 'Q4'],
            series: [{
                name: 'Sales',
                data: [115000, 132000, 148000, 162000],
                color: '#3B82F6'
            }]
        },
        yearly: {
            kpiName: 'Yearly Sales',
            metric: '$',
            categories: ['2020', '2021', '2022', '2023', '2024'],
            series: [{
                name: 'Sales',
                data: [450000, 520000, 580000, 640000, 700000],
                color: '#3B82F6'
            }]
        }
    };

    /**
     * Multi-Series Data (Multiple KPIs on one chart)
     */
    var multiSeriesData = {
        kpiName: 'Sales Performance Overview',
        metric: '$',
        categories: ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun'],
        series: [
            {
                name: 'Revenue',
                data: [15000, 18000, 22000, 19000, 25000, 28000],
                color: '#3B82F6',
                type: 'column'
            },
            {
                name: 'Profit',
                data: [3000, 3600, 4400, 3800, 5000, 5600],
                color: '#22C55E',
                type: 'column'
            },
            {
                name: 'Expenses',
                data: [12000, 14400, 17600, 15200, 20000, 22400],
                color: '#EF4444',
                type: 'line'
            }
        ],
        showTarget: false,
        showAverage: false
    };

    /**
     * Cumulative Data Sample
     */
    var cumulativeData = {
        kpiName: 'Cumulative Sales',
        description: 'Year-to-date cumulative sales',
        metric: '$',
        categories: ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'],
        series: [{
            name: 'Cumulative Sales',
            data: [15000, 33000, 55000, 74000, 99000, 127000, 153000, 183000, 215000, 244000, 279000, 317000],
            color: '#8B5CF6',
            type: 'area'
        }],
        targetValue: 300000,
        showTarget: true,
        yAxisMin: 0,
        yAxisMax: 350000
    };

    /**
     * Helper: Generate random data
     */
    function generateRandomData(count, min, max) {
        var data = [];
        for (var i = 0; i < count; i++) {
            data.push(Math.floor(Math.random() * (max - min + 1)) + min);
        }
        return data;
    }

    /**
     * Helper: Generate date range
     */
    function generateDateRange(startDate, endDate, frequency) {
        var dates = [];
        var current = moment(startDate);
        var end = moment(endDate);

        while (current.isSameOrBefore(end)) {
            dates.push(current.format('YYYY-MM-DD'));

            switch (frequency) {
                case 'Daily':
                    current.add(1, 'days');
                    break;
                case 'Weekly':
                    current.add(1, 'weeks');
                    break;
                case 'Monthly':
                    current.add(1, 'months');
                    break;
                case 'Quarterly':
                    current.add(3, 'months');
                    break;
                case 'Yearly':
                    current.add(1, 'years');
                    break;
            }
        }

        return dates;
    }

    /**
     * Generate custom test data
     */
    function generateCustomData(options) {
        options = options || {};

        var count = options.count || 12;
        var min = options.min || 0;
        var max = options.max || 100;
        var metric = options.metric || '$';
        var kpiName = options.kpiName || 'Sample KPI';

        return {
            kpiName: kpiName,
            metric: metric,
            categories: Array.from({ length: count }, function (_, i) { return 'Period ' + (i + 1); }),
            series: [{
                name: 'Actual',
                data: generateRandomData(count, min, max),
                color: '#3B82F6'
            }],
            targetValue: options.targetValue || ((max + min) / 2),
            showTarget: options.showTarget !== undefined ? options.showTarget : true,
            showAverage: options.showAverage !== undefined ? options.showAverage : true
        };
    }

    // Public API
    return {
        // Sample data
        lineChart: lineChartData,
        columnChart: columnChartData,
        gauge: gaugeData,
        comparison: comparisonChartData,
        area: areaChartData,
        pie: pieChartData,
        drilldown: drilldownData,
        gauges: gaugeDataSamples,
        timeSeries: timeSeriesData,
        multiSeries: multiSeriesData,
        cumulative: cumulativeData,

        // Helpers
        generateRandom: generateRandomData,
        generateDates: generateDateRange,
        generateCustom: generateCustomData
    };

})();

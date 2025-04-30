import React from 'react';
import HighchartsReact from 'highcharts-react-official';
import Highcharts, { PlotAreaOptions } from 'highcharts';
import { TimeRange } from '../../../Models/Portfolio/GraphDataCriteria';
import PopoverButton from '../../../App/Components/PopoverButton';
import { EnumHelper } from '@singularsystems/neo-core';
import ETLoader from '../../../App/Components/ETLoader';
import AppPortfolioData from '../../../Models/Portfolio/AppPortfolioData';
import { observer } from 'mobx-react';
import { IGraphData } from '../../../Models/Portfolio/GraphData';
import { chartColors } from './ChartColors';
import { makeObservable, observable } from 'mobx';

interface ILineChartProps {
    data: AppPortfolioData;
    graphData?: IGraphData;
    suppressSeriesOptions?: boolean;
}

@observer
export default class LineChart extends React.Component<ILineChartProps> {

    @observable
    private hasMounted = false;

    constructor(props: ILineChartProps) {
        super(props);

        makeObservable(this);
    }

    public render() {
        
        const data = this.props.data,
            showSeriesOptions = !this.props.suppressSeriesOptions,
            graphData = this.props.graphData ?? data.getGraphData(data.graphCriteria.seriesId);
            
        return (
            <div>
                <div className="dashboard-main-graph-header">

                    <div className="graph-title">
                        {showSeriesOptions &&
                            <>
                                <h4>Performance</h4>
                                <small>Your Investment over a period of time</small>
                            </>}
                    </div>
                    {data.graphData && !data.graphTask.isBusy &&
                        <div className="graph-criteria content-box grey">
                            <div className="popover-drop-down">
                                <small>Period: {EnumHelper.getItemMetadata(TimeRange, data.graphCriteria.timeRange).display}</small>
                                <PopoverButton menuItems={EnumHelper.asList(TimeRange).map(c => ({ text: c.name, onClick: () => data.setLineGraphTimeRange(c.id as TimeRange) }))} />
                            </div>
                            {showSeriesOptions &&
                                <div className="popover-drop-down ml-3">
                                    <small>{graphData?.title}</small>
                                    <PopoverButton menuItems={data.graphSeriesOptions} dropDownClassName="instruments" />
                                </div>}
                        </div>}
                    {data.graphTask.isBusy && <ETLoader palette="blue" />}
                </div>
                {graphData && this.hasMounted && <HighchartsReact
                    highcharts={Highcharts}
                    options={this.getChartOptions(graphData)} />}
            </div>
        )
    }

    componentDidMount() {
        // Without this, the graph doesn't take up the full width of it's container.
        this.hasMounted = true;
    }

    private getChartOptions(graphData: IGraphData) {

        const symbol = "R";
        const seriesData = graphData.seriesData;
        const chartType = seriesData.length === 1 ? "area" : "line";
        const tooltipHeader = seriesData.length === 1 ? "{point.x:%d %b %Y}<br>" : "{point.series.name}<br>{point.x:%d %b %Y}<br>"

        const chartOptions = {
            chart: { type: chartType, backgroundColor: "transparent" },
            title: { text: undefined },
            xAxis: {
                type: "datetime",
                labels: { format: "{value:%d %b %y}" },
            },
            yAxis: {
                labels: { format: "R{value:,.0f}" },
                title: { text: undefined },
            },
            series: seriesData.map((s, index) => ({
                animation: true,
                marker: { enabled: false },
                tooltip: { valueDecimals: 0, headerFormat: tooltipHeader, pointFormat: "<b>" + symbol + "{point.y}</b>" },
                name: s.seriesName,
                type: chartType,
                data: s.values.map(c => [c.valueDate!.getTime(), c.value]),
                dataLabels: [{ enabled: false }],  
                lineWidth: 3,
                color: chartColors[index % chartColors.length]
            })),
            legend: { enabled: seriesData.length > 1 },
            credits: { enabled: false }
        } as Highcharts.Options;

        if (chartOptions.series!.length === 1) {
            const series = chartOptions.series![0] as PlotAreaOptions;
            series.color = "#369afe";
            
            series.fillColor = {
                linearGradient: { x1: 0, x2: 0, y1: 0, y2: 1 },
                stops: [
                    [0, 'rgba(54, 154, 254, 0.2)'],
                    [0.5, 'rgba(54, 154, 254, 0.05)'],
                    [1, 'rgba(54, 154, 254, 0)']
                ]
            };
        }

        return chartOptions;
    }
}
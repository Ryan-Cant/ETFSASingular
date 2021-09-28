import { Routing } from '@singularsystems/neo-react';

import ModelsView from './ModelsView';
import UIElements from './UIElements';
import LayoutAndEditorsDemo from './LayoutAndEditors';
import FormsAndValidationDemo from './FormsAndValidation';
import ViewParamsDemo from './ViewParams';
import ViewBaseView from './ViewBaseView';
import NumericEditorDemo from './NumericEditor';
import DatePickerDemo from './DatePicker';
import ButtonsDemo from './Buttons';
import ModalDemo from './Modal';
import AlertsDemo from './Alerts';
import GridDemo from './Grid';
import TabsDemo from './Tabs';
import LoadingBarDemo from './LoadingBar';
import DropDownDemo from './DropDown';
import PagingDemo from './PagingView';
import FileDemo from './FileManagerView';
import { countries } from '../../../Models/Demo/Country';
import SliderView from './SliderView';
import ColorPickerView from './ColorPickerView';

export const viewParametersRoute = { name: "View parameters", path: "/demo/viewparams", component: ViewParamsDemo, allowAnonymous: true };

export const demoMenuItem : Routing.IMenuRoute = {
    name: 'Demos', path: "/demo", component: UIElements, allowAnonymous: true, expanded: true, icon: "tablet-alt", children: [
        {
            name: "Layout & Editors", path: "/demo/layout", component: LayoutAndEditorsDemo, allowAnonymous: true
        },
        {
            name: "Forms & Validation", path: "/demo/forms", component: FormsAndValidationDemo, allowAnonymous: true
        },
        {
            name: "View base & Navigation", path: "/demo/viewbase", component: ViewBaseView, allowAnonymous: true,
        },
        /*
            This demonstrates setting default view parameters, so that when you navigate to a page, 
            it will render with an initial state defined by the view parameter values.
        */
        { ...viewParametersRoute, 
            children: countries.map(c => new Routing.MenuRoute(
                viewParametersRoute /* Route specific options */, 
                { name: c.name } /* Specify menu specific properties like name and icon here. */, 
                { country: c.countryCode } /* Named parameter values (try change this to country2). */)) },
        {
            name: "Models", path: "/demo/models", component: ModelsView, allowAnonymous: true
        },
        {
            name: "Buttons", path: "/demo/buttons", component: ButtonsDemo, allowAnonymous: true,
        },
        {
            name: "Drop Down & Radio List", path: "/demo/dropdown", component: DropDownDemo, allowAnonymous: true
        },
        {
            name: "Numeric editor", path: "/demo/numericeditor", component: NumericEditorDemo, allowAnonymous: true
        },
        {
            name: "Date picker", path: "/demo/datepicker", component: DatePickerDemo, allowAnonymous: true
        },
        {
            name: "Modals", path: "/demo/modal", component: ModalDemo, allowAnonymous: true
        },
        {
            name: "Alerts & Toasts", path: "/demo/alerts", component: AlertsDemo, allowAnonymous: true
        },
        {
            name: "Grid", path: "/demo/grid", component: GridDemo, allowAnonymous: true
        },
        {
            name: "Paging", path: "/demo/paging", component: PagingDemo, allowAnonymous: true
        },
        {
            name: "Tabs", path: "/demo/tabs", component: TabsDemo, allowAnonymous: true
        },
        { 
            name: "Loading & Progress", path: "/demo/loadingbar", component: LoadingBarDemo, allowAnonymous: true 
        },
        {
            name: "File management", path: "/demo/files", component: FileDemo, allowAnonymous: true
        },
        {
            name: "Slider", path: '/demo/slider', component: SliderView, allowAnonymous: true
        },
        {
            name: "Color Picker", path: '/demo/colorpicker', component: ColorPickerView, allowAnonymous: true
        }
    ]
};
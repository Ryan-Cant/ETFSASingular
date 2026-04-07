import React from "react";
import { Views } from '@singularsystems/neo-react';

class LoggedOutViewParams { }

export default class LoggedOutView extends Views.ViewBase<Views.EmptyViewModel, LoggedOutViewParams> {

    public static params = new LoggedOutViewParams();

    constructor(props: unknown) {
        super("Logged out", Views.EmptyViewModel, props);
    }

    protected viewParamsUpdated() { }

    public render() {
        return (
            <div>
                <h2>Logged out</h2>

                <p>You have been logged out of the application.</p>
            </div>
        )
    }
}
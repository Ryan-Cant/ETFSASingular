import React from 'react';
import { Neo, Views } from '@singularsystems/neo-react';
import { NeoModel, ModelBase } from '@singularsystems/neo-core';
import { observer } from 'mobx-react';

@NeoModel
export class ColorPickerModel extends ModelBase {
    // Default color
    public color: string = '#000'
}

@observer
export default class ColorPickerView extends Views.ViewBase {

    constructor(props: unknown) {
        super("Color Picker", Views.EmptyViewModel, props);
    }

    private colorModel = new ColorPickerModel();

    public render() {
        return (
            <div>
                <h2>Color Picker</h2>

                <p>
                    This is a color picker demo
                    The documentation for this open source control is here <a href="https://www.npmjs.com/package/react-color" rel="noopener noreferrer" target="_blank">react-color</a>.
                    It is built using the "SketchPicker" component from the library.
                </p>

                <h6>The current hex value is [{this.colorModel.color}]</h6>

                <div className="mt-5">
                    <h5>You must click on the block to open the picker.</h5>
                    <Neo.ColorPicker
                        bind={this.colorModel.meta.color}
                        onChangeEvent={() => console.log('optional event')}
                    />
                </div>
            </div>
        )
    }
}

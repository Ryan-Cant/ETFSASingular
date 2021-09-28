import React from 'react';
import { Neo, Views } from '@singularsystems/neo-react';
import NumberModel from '../../../Models/Demo/NumberModel';
import { observer } from 'mobx-react';
import { Misc } from '@singularsystems/neo-core';

const currencies = [{ text: "Rand", data: "R" }, { text: "Dollar", data: "$" }, { text: "Zim Dollar", data: "Z$" }];
const roundingOptions = [{ text: "Auto round", data: true }, { text: "No rounding", data: false }];

@observer
export default class NumericEditorDemo extends Views.ViewBase {

    constructor(props: unknown) {
        super("Numeric editor", Views.EmptyViewModel, props);
    }

    private model = new NumberModel();

    private changeCurrency(e: React.MouseEvent<HTMLButtonElement>, data?: any) {
        this.model.currency = data;
    }
    private changeRounding(e: React.MouseEvent<HTMLButtonElement>, data?: any) {
        this.model.autoRound = data;
    }

    public render() {
        return (
            <div className="container-xl">
                <h2>Numeric editor</h2>

                <div className="mt-4">
                    
                    <p>
                        The <code>Neo.NumberInput</code> component adds some basic features on top of the text input component to help with the input and display
                        of numbers:
                    </p>
                    <ul className="my-4">
                        <li>On update, converts the string value from the html input element into a number. <br/><em>This is important as you want 1 + 1 = 2. 
                            If you try add the values of two text editors, you will get a result of 11, because the results are concatenated instead of added.</em></li>
                        <li>Prevents updating numeric properties with non numeric characters.</li>
                        <li>Adds a <code>numeric-input</code> class to the input element to allow number specific styling (e.g. right alignment).</li>
                        <li>Formats the bound numeric value using a supplied or default format string.</li>
                    </ul>
                </div>
                <div className="mt-4">
                    <h5>Basic</h5>
                    <p>
                        Numeric properties on your model should be decorated with the <code>@Attributes.Integer()</code> attribute for integers, 
                        or the <code>@Attributes.Float()</code> attribute for floats.
                    </p>
                    <p>
                        An example of each type is shown below. Type in new values below. If you type an invalid value and leave the input, then the original value
                        will be restored.
                    </p>
                    <p>The following two numeric editors are the most basic type, with no props specified apart from the bind property.</p>
                    <Neo.GridLayout>
                        <div>
                            <p>
                                Integer numeric input. The default format string is #,##0 (thousands seperators with no decimals)
                            </p>
                        </div>
                        <Neo.NumberInput bind={this.model.meta.basic} />
                        <div>
                            <p>
                                Float numeric input. The default format string is#,##0.00 (thousands seperators with 2 decimals)
                            </p>
                        </div>
                        <Neo.NumberInput bind={this.model.meta.basicFloat} />
                    </Neo.GridLayout>
                </div>
                <div className="mt-4">
                    <h5>Props</h5>
                    <p>
                        The properties of the numeric editor are specified using the <code>numProps</code> prop. The properties available are described
                        below. <br/>
                        Format settings can also be changed globally using the static properties of the <code>NumberUtils</code> class, including
                        currency, thousands separators and changing the pre-defined number formats.
                    </p>
                </div>
                <div className="mt-5">
                    <h6>Formatting</h6>
                    <Neo.GridLayout>
                        <div>
                            <p>
                                The format can be selected using the <code>format</code> prop. This can be selected using a set of pre-defined formats.
                                You can also specify a custom format string using the <code>formatString</code> prop.
                            </p>
                        </div>
                        <Neo.NumberInput bind={this.model.meta.quantity} numProps={{ formatString: "#,##0;(-#,##0)" }} />
                    </Neo.GridLayout>
                </div>
                <div className="mt-5">
                    <h6>Currency</h6>
                    <Neo.GridLayout>
                        <div>
                            <p>
                                Currency symbols can be changed globally, or by specifying the <code>currencySymbol</code> prop.
                            </p>
                        </div>
                        <Neo.NumberInput bind={this.model.meta.price} 
                            numProps={{ format: Misc.NumberFormat.CurrencyDecimals, currencySymbol: this.model.currency }}
                            append={() => <Neo.Button menuItems={currencies} variant="dark" onClick={this.changeCurrency.bind(this)}>Currency</Neo.Button>} 
                        />
                    </Neo.GridLayout>
                </div>
                <div className="mt-5">
                    <h6>Percentages</h6>
                    <Neo.GridLayout>
                        <div>
                            <p>
                                A numeric editor will automatically multiply percent values by 100 on display, and divide by 100 on input.
                                It will do this if you specify a format string which contains a % symbol or set <code>appendText</code> to a percent
                                symbol.
                            </p>
                            <p>
                                You can disable this behaviour by setting <code>transformPercent</code> = false globally on the <code>NumberUtils</code> class.
                            </p>
                        </div>
                        
                        <div>
                            <Neo.NumberInput className="mb-2" bind={this.model.meta.discount} numProps={{ format: Misc.NumberFormat.PercentDecimals }} />    
                            <Neo.NumberInput bind={this.model.meta.discount} appendText="%" />
                            <small>Raw value: {this.model.discount}</small>
                        </div>
                    </Neo.GridLayout>
                </div>
                <div className="mt-5">
                    <Neo.GridLayout>
                        <div>
                            <h6>Nulls</h6>
                            <p>
                                Numeric editors will normally convert a blank input string to zero. If you clear the normal field to the right, it will set
                                the bound property to zero, as most numeric properties do not allow null.
                            </p>
                        </div>
                        <Neo.FormGroup bind={this.model.meta.normal} />
                        <p>
                            If the property has a <code>Attributes.Nullable()</code> decorator, then the numeric editor it is bound to will convert an
                            empty input string to null.
                        </p>
                        <Neo.FormGroup bind={this.model.meta.nullable} />
                    </Neo.GridLayout>
                </div>
                <div className="mt-4">
                    <h6>Rounding</h6>
                    <Neo.GridLayout alignItems="center">
                        <p>
                            If the value of a property has more decimal places than the format string, it will be displayed as a rounded value.
                            By default, if a user types in more decimal places than the format string allows, the value will be rounded before
                            it's bound property is set. Type in a value of 77.777 in the input to see this. <br />
                            If you want to allow more precision than what is displayed, set the <code>autoRound</code> numProp to false.
                        </p>
                        <div>
                            <Neo.NumberInput
                                bind={this.model.meta.round} 
                                numProps={{ autoRound: this.model.autoRound, formatString: "#,##0.00" }}
                                append={() => <Neo.Button menuItems={roundingOptions} variant="dark" onClick={this.changeRounding.bind(this)}>{this.model.autoRound ? "Auto round" : "No rounding"}</Neo.Button>} />
                            <small>Raw value: {this.model.round}</small>
                        </div>
                    </Neo.GridLayout>
                </div>
                <div className="mt-5">
                    <h6>Read Only</h6>
                    <Neo.GridLayout>
                        <p>
                            Readonly numeric editors (as well as editable ones) will remove the formatting when the input is focused. This allows the values
                            to be copied to other programs. This will not work when the editor is disabled, as it cannot be focused.
                        </p>
                        <Neo.NumberInput bind={this.model.meta.readOnly} isReadOnly prependText="R" />
                    </Neo.GridLayout>
                </div>
            </div>
        )
    }
}
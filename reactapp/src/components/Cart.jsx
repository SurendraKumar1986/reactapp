import React from "react";
import { useCart } from '../ContextApi/Cart'

const Cart = () => {
    const cart = useCart();

    return (
        <div>
            <h1>This is Cart for modification version</h1>
            <ul>
                {cart?.item && Array.isArray(cart.item) ? (
                    cart.item.map((itm, index) => (
                        <li key={itm.id || index}>{itm.name} - {itm.price}</li>
                    ))
                ) : (
                    <p>Your cart is currently empty. Start adding items!</p>
                )}
            </ul>

            <h5>Total amount</h5>

        </div>


    )
}

export default Cart;
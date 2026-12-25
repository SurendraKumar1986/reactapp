import "./Header.css";
import { Link } from "react-router-dom";

const Header = () => {
  return (
    <>
      {/* <header class="header">
        <div class="header-container">
          <a href="/" class="logo">
            Fresh<span>Mart</span>
          </a>

          <div class="search-container">
            <input
              type="text"
              placeholder="Search for products, brands and more..."
            ></input>
          </div>

          <div class="header-actions">
            <Link to="/login" className="header-action">
              <span className="action-icon">👤</span>
              <span className="action-text">Login</span>
            </Link>

            <a href="/account" class="header-action">
              <span class="action-icon">📋</span>
              <span class="action-text">My Account</span>
            </a>

            <a href="/cart" class="header-action cart">
              <span class="action-icon">🛒</span>
              <span class="action-text">Cart</span>
              <span class="cart-count">3</span>
            </a>
          </div>
        </div>
      </header> */}

      <nav class="navigation">
        <div class="nav-container">         
          <Link to="/home">Home</Link>
          <Link to="/contact">Contact Us</Link>
          <Link to="/about">About Us</Link>
          <Link to="/category">Categories</Link>
          <Link to="/product">Products</Link>
        </div>
      </nav>
    </>
  );
};

export default Header;

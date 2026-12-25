import { Link } from "react-router-dom";
import "./common.css";

const Home = () => {
  return (
    <div className="home-page">

      <section className="hero">
        <div className="hero-content">
          <h1>Welcome to MyStore</h1>

          <p>
            Your one-stop destination for quality products
            at the best prices. Shop smarter and save more!
          </p>

          <Link to="/product" className="btn">
            Shop Now
          </Link>
        </div>
      </section>

      <section className="categories">
        <h2>Our Categories</h2>

        <div className="category-grid">
          <div className="category-card">
            <img src="https://images.unsplash.com/photo-1542838132-92c53300491e?w=500" alt="Vegetables" />
            <h3>Vegetables</h3>
          </div>

          <div className="category-card">
            <img src="https://images.unsplash.com/photo-1610832958506-aa56368176cf?w=500" alt="Fruits" />
            <h3>Fruits</h3>
          </div>

          <div className="category-card">
            <img src="https://images.unsplash.com/photo-1610832958506-aa56368176cf?w=500" alt="Bakery" />
            <h3>Bakery</h3>
          </div>

          <div className="category-card">
            <img src="https://images.unsplash.com/photo-1543168256-418811576931?w=500" alt="Groceries" />
            <h3>Groceries</h3>
          </div>
        </div>
      </section>

      <section className="home-about">
        <h2>Quality Products, Better Shopping</h2>
        <p>
          We bring you a wide range of everyday essentials,
          fresh groceries and quality products. Our goal is
          to make shopping convenient, affordable and reliable.
        </p>

        <Link to="/about" className="btn">
          Know More
        </Link>
      </section>

    </div>
  );
};

export default Home;
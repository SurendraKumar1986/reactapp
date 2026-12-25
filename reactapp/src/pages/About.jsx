import "./common.css";

const About = () => {
  return (
    <div className="about-page">

      <section className="about-content">
        <div className="about-image">
          <img
            src="https://images.unsplash.com/photo-1542838132-92c53300491e?w=800"
            alt="Our grocery store"
          />
        </div>

        <div className="about-text">
          <h2>Who We Are</h2>

          <p>
            Welcome to MyStore! We are an online shopping
            platform committed to providing high-quality
            products at affordable prices.
          </p>

          <p>
            We believe shopping should be simple, convenient
            and enjoyable. Our platform offers a wide range
            of groceries, daily essentials and household
            products to meet your everyday needs.
          </p>

          <p>
            Customer satisfaction, product quality and
            reliable service are our top priorities.
          </p>
        </div>
      </section>

      <section className="mission-section">
        <div className="mission-card">
          <h2>Our Mission</h2>
          <p>
            To provide customers with quality products,
            affordable prices and a convenient shopping
            experience.
          </p>
        </div>

        <div className="mission-card">
          <h2>Our Vision</h2>
          <p>
            To become a trusted online shopping destination
            by delivering value, convenience and customer
            satisfaction.
          </p>
        </div>

        <div className="mission-card">
          <h2>Our Values</h2>
          <p>
            Quality, transparency, customer satisfaction,
            trust and continuous improvement.
          </p>
        </div>
      </section>

    </div>
  );
};

export default About;
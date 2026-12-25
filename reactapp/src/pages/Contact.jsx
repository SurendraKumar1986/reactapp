import { useState } from "react";
import "./common.css";

const Contact = () => {

  const [formData, setFormData] = useState({
    name: "",
    email: "",
    subject: "",
    message: ""
  });

  const handleChange = (e) => {
    setFormData({
      ...formData,
      [e.target.name]: e.target.value
    });
  };

  const handleSubmit = (e) => {
    e.preventDefault();

    console.log("Contact Details:", formData);

    alert("Thank you! Your message has been submitted.");

    setFormData({
      name: "",
      email: "",
      subject: "",
      message: ""
    });
  };

  return (
    <div className="contact-page">

      <section className="contact-container">

        <div className="contact-info">
          <h2>Get In Touch</h2>

          <p>
            Have questions about our products or services?
            Contact our support team. We are happy to help.
          </p>

          <div className="info-item">
            <h3>📍 Address</h3>
            <p>New Delhi, India</p>
          </div>

          <div className="info-item">
            <h3>📧 Email</h3>
            <p>support@mystore.com</p>
          </div>

          <div className="info-item">
            <h3>📞 Phone</h3>
            <p>+91 9876543210</p>
          </div>

          <div className="info-item">
            <h3>⏰ Working Hours</h3>
            <p>Monday - Saturday: 9 AM - 6 PM</p>
          </div>
        </div>

        <div className="contact-form">
          <h2>Send Us a Message</h2>

          <form onSubmit={handleSubmit}>

            <input
              type="text"
              name="name"
              placeholder="Your Name"
              value={formData.name}
              onChange={handleChange}
              required
            />

            <input
              type="email"
              name="email"
              placeholder="Your Email"
              value={formData.email}
              onChange={handleChange}
              required
            />

            <input
              type="text"
              name="subject"
              placeholder="Subject"
              value={formData.subject}
              onChange={handleChange}
              required
            />

            <textarea
              name="message"
              placeholder="Your Message"
              rows="5"
              value={formData.message}
              onChange={handleChange}
              required
            />

            <button type="submit" className="btn">
              Send Message
            </button>

          </form>
        </div>

      </section>

    </div>
  );
};

export default Contact;
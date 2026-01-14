import { useState } from 'react';
import { User, Phone, Calendar, Loader2, CheckCircle } from 'lucide-react';
import { Button } from '../../../shared/button';
import { Input } from '../../../shared/input';
import { Card } from '../../../shared/card';
import { useCreateStudentProfile } from '../../../shared/api/students';

interface FormData {
  firstName: string;
  lastName: string;
  dateOfBirth: string;
  phoneNumber: string;
}

interface FormErrors {
  firstName?: string;
  lastName?: string;
  dateOfBirth?: string;
  phoneNumber?: string;
  general?: string;
}

export function ParentRegistration() {
  const [formData, setFormData] = useState<FormData>({
    firstName: '',
    lastName: '',
    dateOfBirth: '',
    phoneNumber: '',
  });
  const [errors, setErrors] = useState<FormErrors>({});
  const [isSuccess, setIsSuccess] = useState(false);

  const createProfile = useCreateStudentProfile();

  const validateForm = (): boolean => {
    const newErrors: FormErrors = {};

    if (!formData.firstName.trim()) {
      newErrors.firstName = "Ім'я обов'язкове";
    } else if (formData.firstName.trim().length < 2) {
      newErrors.firstName = "Ім'я має містити мінімум 2 символи";
    }

    if (!formData.lastName.trim()) {
      newErrors.lastName = "Прізвище обов'язкове";
    } else if (formData.lastName.trim().length < 2) {
      newErrors.lastName = "Прізвище має містити мінімум 2 символи";
    }

    if (!formData.dateOfBirth) {
      newErrors.dateOfBirth = "Дата народження обов'язкова";
    } else {
      const birthDate = new Date(formData.dateOfBirth);
      const today = new Date();
      const age = today.getFullYear() - birthDate.getFullYear();
      if (age < 16 || age > 100) {
        newErrors.dateOfBirth = "Вік має бути від 16 до 100 років";
      }
    }

    if (!formData.phoneNumber.trim()) {
      newErrors.phoneNumber = "Номер телефону обов'язковий";
    } else {
      const phoneRegex = /^\+?[\d\s\-()]{10,}$/;
      if (!phoneRegex.test(formData.phoneNumber)) {
        newErrors.phoneNumber = "Невірний формат номера телефону";
      }
    }

    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const handleChange = (field: keyof FormData) => (
    e: React.ChangeEvent<HTMLInputElement>
  ) => {
    setFormData((prev) => ({ ...prev, [field]: e.target.value }));
    // Clear error when user starts typing
    if (errors[field]) {
      setErrors((prev) => ({ ...prev, [field]: undefined }));
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    if (!validateForm()) {
      return;
    }

    try {
      await createProfile.mutateAsync({
        firstName: formData.firstName.trim(),
        lastName: formData.lastName.trim(),
        dateOfBirth: formData.dateOfBirth,
        phoneNumber: formData.phoneNumber.trim(),
      });
      setIsSuccess(true);
    } catch (err) {
      if (err instanceof Error) {
        setErrors({ general: err.message || 'Не вдалося створити профіль' });
      } else {
        setErrors({ general: 'Не вдалося створити профіль' });
      }
    }
  };

  if (isSuccess) {
    return (
      <div className="min-h-screen bg-[#F4F5F7] flex items-center justify-center p-4">
        <Card className="bg-white border border-[#DFE1E6] max-w-md w-full p-8">
          <div className="text-center">
            <div className="w-16 h-16 bg-[#E3FCEF] rounded-full flex items-center justify-center mx-auto mb-4">
              <CheckCircle className="w-8 h-8 text-[#00875A]" />
            </div>
            <h2 className="text-xl font-semibold text-[#172B4D] mb-2">
              Профіль успішно створено!
            </h2>
            <p className="text-[#5E6C84] mb-6">
              Ваші дані збережено. Тепер ви можете продовжити роботу з системою.
            </p>
            <Button
              onClick={() => window.location.reload()}
              className="bg-[#0052CC] hover:bg-[#0747A6] text-white"
            >
              Продовжити
            </Button>
          </div>
        </Card>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-[#F4F5F7] flex items-center justify-center p-4">
      <Card className="bg-white border border-[#DFE1E6] max-w-lg w-full p-8">
        <div className="text-center mb-6">
          <h1 className="text-2xl font-semibold text-[#172B4D] mb-2">
            Заповніть ваш профіль
          </h1>
          <p className="text-[#5E6C84]">
            Будь ласка, введіть ваші персональні дані для завершення реєстрації
          </p>
        </div>

        <form onSubmit={handleSubmit} className="space-y-5">
          {/* First Name */}
          <div>
            <label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
              Ім'я
            </label>
            <div className="relative">
              <User className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-[#5E6C84]" />
              <Input
                type="text"
                placeholder="Введіть ваше ім'я"
                value={formData.firstName}
                onChange={handleChange('firstName')}
                className={`pl-10 bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D] placeholder-[#5E6C84] focus:bg-white focus:border-[#0052CC] ${
                  errors.firstName ? 'border-[#DE350B] focus:border-[#DE350B]' : ''
                }`}
              />
            </div>
            {errors.firstName && (
              <p className="text-[#DE350B] text-xs mt-1">{errors.firstName}</p>
            )}
          </div>

          {/* Last Name */}
          <div>
            <label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
              Прізвище
            </label>
            <div className="relative">
              <User className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-[#5E6C84]" />
              <Input
                type="text"
                placeholder="Введіть ваше прізвище"
                value={formData.lastName}
                onChange={handleChange('lastName')}
                className={`pl-10 bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D] placeholder-[#5E6C84] focus:bg-white focus:border-[#0052CC] ${
                  errors.lastName ? 'border-[#DE350B] focus:border-[#DE350B]' : ''
                }`}
              />
            </div>
            {errors.lastName && (
              <p className="text-[#DE350B] text-xs mt-1">{errors.lastName}</p>
            )}
          </div>

          {/* Date of Birth */}
          <div>
            <label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
              Дата народження
            </label>
            <div className="relative">
              <Calendar className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-[#5E6C84]" />
              <Input
                type="date"
                value={formData.dateOfBirth}
                onChange={handleChange('dateOfBirth')}
                className={`pl-10 bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D] focus:bg-white focus:border-[#0052CC] ${
                  errors.dateOfBirth ? 'border-[#DE350B] focus:border-[#DE350B]' : ''
                }`}
              />
            </div>
            {errors.dateOfBirth && (
              <p className="text-[#DE350B] text-xs mt-1">{errors.dateOfBirth}</p>
            )}
          </div>

          {/* Phone Number */}
          <div>
            <label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
              Номер телефону
            </label>
            <div className="relative">
              <Phone className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-[#5E6C84]" />
              <Input
                type="tel"
                placeholder="+380 XX XXX XX XX"
                value={formData.phoneNumber}
                onChange={handleChange('phoneNumber')}
                className={`pl-10 bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D] placeholder-[#5E6C84] focus:bg-white focus:border-[#0052CC] ${
                  errors.phoneNumber ? 'border-[#DE350B] focus:border-[#DE350B]' : ''
                }`}
              />
            </div>
            {errors.phoneNumber && (
              <p className="text-[#DE350B] text-xs mt-1">{errors.phoneNumber}</p>
            )}
          </div>

          {/* General Error */}
          {errors.general && (
            <div className="bg-[#FFEBE6] border border-[#DE350B] rounded-md p-3">
              <p className="text-[#DE350B] text-sm">{errors.general}</p>
            </div>
          )}

          {/* Submit Button */}
          <Button
            type="submit"
            disabled={createProfile.isPending}
            className="w-full bg-[#0052CC] hover:bg-[#0747A6] text-white py-3 mt-6"
          >
            {createProfile.isPending ? (
              <>
                <Loader2 className="w-4 h-4 mr-2 animate-spin" />
                Збереження...
              </>
            ) : (
              'Зберегти профіль'
            )}
          </Button>
        </form>
      </Card>
    </div>
  );
}
